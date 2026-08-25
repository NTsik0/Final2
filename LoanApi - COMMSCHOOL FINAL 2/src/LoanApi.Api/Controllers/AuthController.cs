namespace LoanApi.Api.Controllers;

using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

/// <summary>Registration and login. No authentication required.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>Registers a new User account (Accountants are provisioned separately).</summary>
    /// <response code="201">User created; returns a JWT.</response>
    /// <response code="400">Validation failed.</response>
    /// <response code="409">Username already taken.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterUserDto dto, CancellationToken ct)
    {
        var result = await _authService.RegisterAsync(dto, ct);
        return CreatedAtAction(nameof(Register), new { id = result.UserId }, result);
    }

    /// <summary>Logs in as either a User or an Accountant and returns a JWT.</summary>
    /// <response code="200">Login succeeded.</response>
    /// <response code="401">Invalid username or password.</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var result = await _authService.LoginAsync(dto, ct);
        return Ok(result);
    }
}
