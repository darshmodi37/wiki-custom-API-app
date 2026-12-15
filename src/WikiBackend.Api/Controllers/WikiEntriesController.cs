using Microsoft.AspNetCore.Mvc;
using WikiBackend.Application.DTOs;
using WikiBackend.Application.Services;

namespace WikiBackend.Api.Controllers;

/// <summary>Manages wiki entries — the core content unit of the wiki.</summary>
[ApiController]
[Route("api/v1/wiki-entries")]
[Produces("application/json")]
public sealed class WikiEntriesController(WikiService wikiService) : ControllerBase
{
    /// <summary>Returns a paginated list of all non-archived wiki entries.</summary>
    /// <param name="page">1-based page number (default: 1).</param>
    /// <param name="pageSize">Number of items per page, 1–100 (default: 20).</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<WikiEntryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) return BadRequest("page must be >= 1.");
        if (pageSize is < 1 or > 100) return BadRequest("pageSize must be between 1 and 100.");
        var result = await wikiService.GetAllAsync(page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>Returns a single wiki entry by its unique identifier.</summary>
    /// <param name="id">The entry's GUID.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WikiEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var entry = await wikiService.GetByIdAsync(id, cancellationToken);
        return entry is null ? NotFound() : Ok(entry);
    }

    /// <summary>Returns a single wiki entry by its URL-friendly slug.</summary>
    /// <param name="slug">The entry's slug (e.g. "getting-started").</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpGet("by-slug/{slug}")]
    [ProducesResponseType(typeof(WikiEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken cancellationToken = default)
    {
        var entry = await wikiService.GetBySlugAsync(slug, cancellationToken);
        return entry is null ? NotFound() : Ok(entry);
    }

    /// <summary>Searches wiki entries by keyword across title and content.</summary>
    /// <param name="q">Search query string.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IReadOnlyList<WikiEntryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest("Search query must not be empty.");
        var results = await wikiService.SearchAsync(q, cancellationToken);
        return Ok(results);
    }

    /// <summary>Creates a new wiki entry.</summary>
    /// <param name="request">The entry data.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpPost]
    [ProducesResponseType(typeof(WikiEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateWikiEntryRequest request, CancellationToken cancellationToken = default)
    {
        var entry = await wikiService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = entry.Id }, entry);
    }

    /// <summary>Replaces an existing wiki entry's content.</summary>
    /// <param name="id">The entry's GUID.</param>
    /// <param name="request">The updated entry data.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(WikiEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWikiEntryRequest request, CancellationToken cancellationToken = default)
    {
        var entry = await wikiService.UpdateAsync(id, request, cancellationToken);
        return entry is null ? NotFound() : Ok(entry);
    }

    /// <summary>Permanently deletes a wiki entry.</summary>
    /// <param name="id">The entry's GUID.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await wikiService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
