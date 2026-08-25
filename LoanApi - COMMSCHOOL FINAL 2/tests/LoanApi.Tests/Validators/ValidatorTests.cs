namespace LoanApi.Tests.Validators;

using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.Validators;
using LoanApi.Domain.Enums;
using Xunit;

public class ValidatorTests
{
    [Fact]
    public void RegisterUserDtoValidator_Underage_IsInvalid()
    {
        var validator = new RegisterUserDtoValidator();
        var dto = new RegisterUserDto
        {
            FirstName = "Kid",
            LastName = "Test",
            Username = "kidtest",
            Age = 15,
            Email = "kid@example.com",
            MonthlyIncome = 0,
            Password = "password"
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void RegisterUserDtoValidator_ValidDto_IsValid()
    {
        var validator = new RegisterUserDtoValidator();
        var dto = new RegisterUserDto
        {
            FirstName = "Ann",
            LastName = "Test",
            Username = "anntest",
            Age = 22,
            Email = "ann@example.com",
            MonthlyIncome = 1200,
            Password = "password"
        };

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateLoanDtoValidator_ZeroAmount_IsInvalid()
    {
        var validator = new CreateLoanDtoValidator();
        var dto = new CreateLoanDto
        {
            LoanType = LoanType.QuickLoan,
            Amount = 0,
            Currency = Currency.GEL,
            LoanPeriodMonths = 6
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void CreateLoanDtoValidator_NegativePeriod_IsInvalid()
    {
        var validator = new CreateLoanDtoValidator();
        var dto = new CreateLoanDto
        {
            LoanType = LoanType.AutoLoan,
            Amount = 100,
            Currency = Currency.USD,
            LoanPeriodMonths = -1
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void CreateLoanDtoValidator_ValidDto_IsValid()
    {
        var validator = new CreateLoanDtoValidator();
        var dto = new CreateLoanDto
        {
            LoanType = LoanType.Installment,
            Amount = 1500,
            Currency = Currency.GEL,
            LoanPeriodMonths = 12
        };

        var result = validator.Validate(dto);

        Assert.True(result.IsValid);
    }
}
