namespace LoanApi.Application.Validators;

using FluentValidation;
using LoanApi.Application.DTOs.Loan;

public class CreateLoanDtoValidator : AbstractValidator<CreateLoanDto>
{
    public CreateLoanDtoValidator()
    {
        RuleFor(x => x.LoanType).IsInEnum();
        RuleFor(x => x.Currency).IsInEnum();
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.LoanPeriodMonths).InclusiveBetween(1, 360);
    }
}
