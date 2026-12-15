using Microsoft.AspNetCore.Mvc;
using WikiBackend.Application.DTOs;
using WikiBackend.Application.Services;

namespace WikiBackend.Api.Controllers;

/// <summary>Provides caller-aware access to wiki pages.</summary>
[ApiController]
[Route("api/v1/pages")]
[Produces("application/json")]
public sealed class PagesController(PageShareService pageShareService) : ControllerBase
{
    /// <summary>Returns a page's content filtered by the caller's share level.</summary>
    /// <param name="pageId">The page GUID.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    /// <remarks>
    /// Caller identity is read from the X-Caller-Id header.
    /// VIEW share: returns published content; EDIT share: returns draft content.
    /// Draft/Review pages return 403 to VIEW-only callers.
    /// TODO: replace X-Caller-Id with JWT ClaimsPrincipal when auth is wired.
    /// </remarks>
    [HttpGet("{pageId:guid}")]
    [ProducesResponseType(typeof(PageDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPage(
        Guid pageId, CancellationToken cancellationToken = default)
    {
        if (!TryGetCallerId(out var callerId))
            return BadRequest("X-Caller-Id header is required and must be a valid GUID.");

        var (page, forbidden) = await pageShareService.GetPageForCallerAsync(pageId, callerId, cancellationToken);

        if (forbidden) return Forbid();
        if (page is null) return NotFound();
        return Ok(page);
    }

    private bool TryGetCallerId(out Guid callerId)
    {
        callerId = Guid.Empty;
        return Request.Headers.TryGetValue("X-Caller-Id", out var raw)
            && Guid.TryParse(raw, out callerId);
    }
}
