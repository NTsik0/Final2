namespace LoanApi.Application.Mappings;

using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.DTOs.User;
using LoanApi.Domain.Entities;

/// <summary>Small hand-written mapping layer (kept dependency-free rather than pulling in AutoMapper).</summary>
public static class MappingExtensions
{
    public static UserResponseDto ToResponseDto(this User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Username = user.Username,
        Age = user.Age,
        Email = user.Email,
        MonthlyIncome = user.MonthlyIncome,
        IsBlocked = user.IsBlocked,
        CreatedAtUtc = user.CreatedAtUtc
    };

    public static LoanResponseDto ToResponseDto(this Loan loan) => new()
    {
        Id = loan.Id,
        UserId = loan.UserId,
        LoanType = loan.LoanType,
        Amount = loan.Amount,
        Currency = loan.Currency,
        LoanPeriodMonths = loan.LoanPeriodMonths,
        Status = loan.Status,
        CreatedAtUtc = loan.CreatedAtUtc,
        UpdatedAtUtc = loan.UpdatedAtUtc
    };
}
