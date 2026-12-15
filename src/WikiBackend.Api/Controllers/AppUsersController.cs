using Microsoft.AspNetCore.Mvc;
using WikiBackend.Application.Abstractions;
using WikiBackend.Application.DTOs;

namespace WikiBackend.Api.Controllers;

/// <summary>Provides user search for the mobile sharing user-picker.</summary>
[ApiController]
[Route("api/v1/users")]
[Produces("application/json")]
public sealed class AppUsersController(IAppUserRepository userRepository) : ControllerBase
{
    /// <summary>Searches users by name or email (max 20 results).</summary>
    /// <param name="search">Partial name or email query.</param>
    /// <param name="cancellationToken">Propagates notification that the request was cancelled.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<AppUserDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] string search,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(search))
            return BadRequest("search query must not be empty.");

        var users = await userRepository.SearchAsync(search.Trim(), cancellationToken);
        return Ok(users.Select(u => new AppUserDto(u.Id, u.Email, u.Name, u.Role)).ToList());
    }
}
