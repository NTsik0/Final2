namespace LoanApi.Application.DTOs.Loan;

using LoanApi.Domain.Enums;

/// <summary>Only the owning user may update, and only while the loan is still Processing.</summary>
public class UpdateLoanDto
{
    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public int LoanPeriodMonths { get; set; }
}
