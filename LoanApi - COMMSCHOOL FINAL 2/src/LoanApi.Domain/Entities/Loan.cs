namespace LoanApi.Domain.Entities;

using LoanApi.Domain.Common;
using LoanApi.Domain.Enums;

/// <summary> 
/// LOAN ebi tito uzerze itto romaris foreign key ti ganisaxvreba UserId
/// A loan application, owned by exactly one User via a foreign key (UserId).
/// </summary>
public class Loan : BaseEntity
{
    public int UserId { get; set; }
    public User? User { get; set; }

    public LoanType LoanType { get; set; }
    public decimal Amount { get; set; }
    public Currency Currency { get; set; }
    public int LoanPeriodMonths { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Processing;
}
