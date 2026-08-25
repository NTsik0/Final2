namespace LoanApi.Application.Validators;

using FluentValidation;
using LoanApi.Application.DTOs.User;

public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Age).InclusiveBetween(18, 100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.MonthlyIncome).GreaterThanOrEqualTo(0);
    }
}
