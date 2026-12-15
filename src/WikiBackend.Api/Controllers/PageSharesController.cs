using Microsoft.AspNetCore.Mvc;
using WikiBackend.Application.DTOs;
using WikiBackend.Application.Services;

namespace WikiBackend.Api.Controllers;

/// <summary>Manages per-user page shares independent of folder/page visibility.</summary>
[ApiController]
[Route("api/v1/pages/{pageId:guid}/shares")]
[Produces("application/json")]
public sealed class PageSharesController(PageShareService pageShareService) : ControllerBase
{
    /// <summary>Lists all users who have been explicitly shared this page.</summary>
    /// <param name="pageId">The page GUID.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    /// <remarks>Caller must hold an EDIT share on the page. TODO: replace X-Caller-Id with JWT ClaimsPrincipal.</remarks>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PageShareDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetShares(Guid pageId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return BadRequest("X-Caller-Id header is required and must be a valid GUID.");

        var (shares, forbidden) = await pageShareService.GetSharesAsync(pageId, callerId, cancellationToken);

        if (forbidden) return Forbid();
        if (shares is null) return NotFound();
        return Ok(shares);
    }

    /// <summary>Grants or updates a user's access level for this page.</summary>
    /// <param name="pageId">The page GUID.</param>
    /// <param name="userId">The target user GUID.</param>
    /// <param name="request">The desired access level.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpPut("{userId:guid}")]
    [ProducesResponseType(typeof(PageShareDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertShare(
        Guid pageId, Guid userId,
        [FromBody] UpsertPageShareRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return BadRequest("X-Caller-Id header is required and must be a valid GUID.");

        var (share, notFound, forbidden) = await pageShareService.UpsertShareAsync(
            pageId, userId, request.AccessLevel, callerId, cancellationToken);

        if (forbidden) return Forbid();
        if (notFound) return NotFound();
        return Ok(share);
    }

    /// <summary>Revokes a user's access to this page.</summary>
    /// <param name="pageId">The page GUID.</param>
    /// <param name="userId">The target user GUID.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpDelete("{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeShare(
        Guid pageId, Guid userId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return BadRequest("X-Caller-Id header is required and must be a valid GUID.");

        var (deleted, notFound, forbidden) = await pageShareService.RevokeShareAsync(
            pageId, userId, callerId, cancellationToken);

        if (forbidden) return Forbid();
        if (notFound) return NotFound();
        return NoContent();
    }

    private bool TryGetCallerId(out Guid callerId)
    {
        callerId = Guid.Empty;
        return Request.Headers.TryGetValue("X-Caller-Id", out var raw)
            && Guid.TryParse(raw, out callerId);
    }
}
