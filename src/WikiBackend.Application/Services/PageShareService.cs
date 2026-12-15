using WikiBackend.Application.Abstractions;
using WikiBackend.Application.DTOs;
using WikiBackend.Domain.Entities;
using WikiBackend.Domain.Enums;

namespace WikiBackend.Application.Services;

public sealed class PageShareService(
    IPageRepository pageRepository,
    IPageShareRepository shareRepository,
    IAppUserRepository userRepository,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Returns the page content visible to the caller based on their share level.
    /// VIEW share: published content only; EDIT share: full (draft) content.
    /// Returns null when the caller has no share at all.
    /// </summary>
    public async Task<(PageDto? page, bool forbidden)> GetPageForCallerAsync(
        Guid pageId, Guid callerId, CancellationToken cancellationToken = default)
    {
        var page = await pageRepository.GetByIdAsync(pageId, cancellationToken);
        if (page is null) return (null, false);

        var share = await shareRepository.GetByPageAndUserAsync(pageId, callerId, cancellationToken);
        if (share is null) return (null, true); // caller has no access at all

        // Draft and Review pages are only accessible to callers with EDIT rights.
        if (page.Status != PageStatus.Published && share.AccessLevel == ShareAccessLevel.View)
            return (null, true);

        // VIEW callers see published snapshot; EDIT callers see the working draft.
        var content = share.AccessLevel == ShareAccessLevel.View
            ? (page.PublishedContent ?? string.Empty)
            : page.Content;

        return (MapToDto(page, content), false);
    }

    /// <summary>Returns all shares for a page. Caller must hold an EDIT share to list shares.</summary>
    public async Task<(IReadOnlyList<PageShareDto>? shares, bool forbidden)> GetSharesAsync(
        Guid pageId, Guid callerId, CancellationToken cancellationToken = default)
    {
        var page = await pageRepository.GetByIdAsync(pageId, cancellationToken);
        if (page is null) return (null, false);

        if (!await CallerCanManageSharesAsync(pageId, callerId, cancellationToken))
            return (null, true);

        var shares = await shareRepository.GetByPageIdAsync(pageId, cancellationToken);
        return (shares.Select(MapShareToDto).ToList(), false);
    }

    /// <summary>Creates or updates a share. Caller must hold an EDIT share.</summary>
    public async Task<(PageShareDto? share, bool notFound, bool forbidden)> UpsertShareAsync(
        Guid pageId, Guid targetUserId, ShareAccessLevel accessLevel, Guid callerId,
        CancellationToken cancellationToken = default)
    {
        var page = await pageRepository.GetByIdAsync(pageId, cancellationToken);
        if (page is null) return (null, true, false);

        var targetUser = await userRepository.GetByIdAsync(targetUserId, cancellationToken);
        if (targetUser is null) return (null, true, false);

        if (!await CallerCanManageSharesAsync(pageId, callerId, cancellationToken))
            return (null, false, true);

        var existing = await shareRepository.GetByPageAndUserAsync(pageId, targetUserId, cancellationToken);
        if (existing is not null)
        {
            existing.AccessLevel = accessLevel;
            existing.UpdatedAt = DateTimeOffset.UtcNow;
        }
        else
        {
            existing = new PageShare
            {
                PageId = pageId,
                UserId = targetUserId,
                AccessLevel = accessLevel,
            };
        }

        await shareRepository.UpsertAsync(existing, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        existing.User = targetUser;
        return (MapShareToDto(existing), false, false);
    }

    /// <summary>Removes a share. Caller must hold an EDIT share.</summary>
    public async Task<(bool deleted, bool notFound, bool forbidden)> RevokeShareAsync(
        Guid pageId, Guid targetUserId, Guid callerId, CancellationToken cancellationToken = default)
    {
        var page = await pageRepository.GetByIdAsync(pageId, cancellationToken);
        if (page is null) return (false, true, false);

        if (!await CallerCanManageSharesAsync(pageId, callerId, cancellationToken))
            return (false, false, true);

        var deleted = await shareRepository.DeleteAsync(pageId, targetUserId, cancellationToken);
        if (!deleted) return (false, true, false);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return (true, false, false);
    }

    // A caller can manage shares on a page when they hold an EDIT share.
    // TODO: replace with JWT ClaimsPrincipal role check (ADMIN/EDITOR bypass) when auth is wired.
    private async Task<bool> CallerCanManageSharesAsync(
        Guid pageId, Guid callerId, CancellationToken cancellationToken)
    {
        var callerShare = await shareRepository.GetByPageAndUserAsync(pageId, callerId, cancellationToken);
        return callerShare?.AccessLevel == ShareAccessLevel.Edit;
    }

    private static PageDto MapToDto(Page page, string visibleContent) =>
        new(page.Id, page.Title, page.Slug, visibleContent,
            page.Status, page.Tags.ToList(), page.CreatedAt, page.UpdatedAt, page.PublishedAt);

    private static PageShareDto MapShareToDto(PageShare share) =>
        new(share.PageId, share.UserId,
            share.User?.Email ?? string.Empty,
            share.User?.Name ?? string.Empty,
            share.AccessLevel, share.CreatedAt, share.UpdatedAt);
}
