namespace LoanApi.Application.DTOs.Loan;

using LoanApi.Domain.Enums;

/// <summary>Accountant-only: change a loan's status.</summary>
public class UpdateLoanStatusDto
{
    public LoanStatus Status { get; set; }
}
