namespace LoanApi.Api.Controllers;

using LoanApi.Application.DTOs.User;
using LoanApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>User profile management. Requires a valid JWT.</summary>
[ApiController]
[Route("api/user")]
[Authorize]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    /// <summary>Accountant-only: list every registered user.</summary>
    [HttpGet]
    [Authorize(Roles = "Accountant")]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _userService.GetAllAsync(ct));
    }

    /// <summary>Returns a user by id. A User may only fetch their own record; an Accountant may fetch anyone's.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponseDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await _userService.GetByIdAsync(id, ct));
    }

    /// <summary>Updates the caller's own profile.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserResponseDto>> Update(int id, [FromBody] UpdateUserDto dto, CancellationToken ct)
    {
        return Ok(await _userService.UpdateAsync(id, dto, ct));
    }

    /// <summary>Accountant-only: block or unblock a user (optionally for a fixed number of hours).</summary>
    [HttpPatch("{id:int}/block")]
    [Authorize(Roles = "Accountant")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UserResponseDto>> SetBlocked(int id, [FromBody] SetUserBlockedDto dto, CancellationToken ct)
    {
        return Ok(await _userService.SetBlockedAsync(id, dto, ct));
    }
}
