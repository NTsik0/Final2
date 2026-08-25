namespace LoanApi.Application.Validators;

using FluentValidation;
using LoanApi.Application.DTOs.Loan;

public class UpdateLoanStatusDtoValidator : AbstractValidator<UpdateLoanStatusDto>
{
    public UpdateLoanStatusDtoValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
    }
}
