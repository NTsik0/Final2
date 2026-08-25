namespace LoanApi.Api.Controllers;

using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

/// <summary>Loan application management. Requires a valid JWT.</summary>
[ApiController]
[Route("api/loan")]
[Authorize]
[Produces("application/json")]
public class LoansController : ControllerBase
{
    private readonly ILoanService _loanService;
    public LoansController(ILoanService loanService) => _loanService = loanService;

    /// <summary>User-only: submit a new loan application. Blocked users are rejected.</summary>
    [HttpPost]
    [Authorize(Roles = "User")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoanResponseDto>> Create([FromBody] CreateLoanDto dto, CancellationToken ct)
    {
        var loan = await _loanService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, loan);
    }

    /// <summary>Accountant-only: every loan in the system.</summary>
    [HttpGet]
    [Authorize(Roles = "Accountant")]
    [ProducesResponseType(typeof(IReadOnlyList<LoanResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoanResponseDto>>> GetAll(CancellationToken ct)
    {
        return Ok(await _loanService.GetAllAsync(ct));
    }

    /// <summary>User-only: the caller's own loans.</summary>
    [HttpGet("mine")]
    [Authorize(Roles = "User")]
    [ProducesResponseType(typeof(IReadOnlyList<LoanResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<LoanResponseDto>>> GetMine(CancellationToken ct)
    {
        return Ok(await _loanService.GetMineAsync(ct));
    }

    /// <summary>A single loan by id. Users may only view their own; Accountants may view any.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanResponseDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await _loanService.GetByIdAsync(id, ct));
    }

    /// <summary>
    /// Updates a loan. A User may only edit their own loan while it is still "Processing";
    /// an Accountant may edit any loan regardless of status.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoanResponseDto>> Update(int id, [FromBody] UpdateLoanDto dto, CancellationToken ct)
    {
        return Ok(await _loanService.UpdateAsync(id, dto, ct));
    }

    /// <summary>
    /// Deletes a loan. A User may only delete their own loan while it is still "Processing";
    /// an Accountant may delete any loan regardless of status.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _loanService.DeleteAsync(id, ct);
        return NoContent();
    }

    /// <summary>Accountant-only: approve, reject, or reset a loan's status.</summary>
    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Accountant")]
    [ProducesResponseType(typeof(LoanResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<LoanResponseDto>> UpdateStatus(int id, [FromBody] UpdateLoanStatusDto dto, CancellationToken ct)
    {
        return Ok(await _loanService.UpdateStatusAsync(id, dto, ct));
    }
}
