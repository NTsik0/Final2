namespace LoanApi.Application.DTOs.Loan;

using LoanApi.Domain.Enums;

public class CreateLoanDto
{
    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public int LoanPeriodMonths { get; set; }
}
