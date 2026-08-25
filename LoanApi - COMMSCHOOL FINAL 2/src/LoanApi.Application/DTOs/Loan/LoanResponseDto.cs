namespace LoanApi.Application.DTOs.Loan;

using LoanApi.Domain.Enums;

public class LoanResponseDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public int LoanPeriodMonths { get; set; }
    public LoanStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
