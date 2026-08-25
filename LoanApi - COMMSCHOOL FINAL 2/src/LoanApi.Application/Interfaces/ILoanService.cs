namespace LoanApi.Application.Interfaces;

using LoanApi.Application.DTOs.Loan;

public interface ILoanService
{
    Task<LoanResponseDto> CreateAsync(CreateLoanDto dto, CancellationToken ct = default);

    /// <summary>Accountants see any loan; Users only their own.</summary>
    Task<LoanResponseDto> GetByIdAsync(int loanId, CancellationToken ct = default);

    /// <summary>Accountant-only: every loan in the system.</summary>
    Task<IReadOnlyList<LoanResponseDto>> GetAllAsync(CancellationToken ct = default);

    /// <summary>The current user's own loans.</summary>
    Task<IReadOnlyList<LoanResponseDto>> GetMineAsync(CancellationToken ct = default);

    /// <summary>Owner-only, and only while Status == Processing.</summary>
    Task<LoanResponseDto> UpdateAsync(int loanId, UpdateLoanDto dto, CancellationToken ct = default);

    /// <summary>Owner-only, and only while Status == Processing.</summary>
    Task DeleteAsync(int loanId, CancellationToken ct = default);

    /// <summary>Accountant-only: approve/reject/reset a loan's status.</summary>
    Task<LoanResponseDto> UpdateStatusAsync(int loanId, UpdateLoanStatusDto dto, CancellationToken ct = default);
}
