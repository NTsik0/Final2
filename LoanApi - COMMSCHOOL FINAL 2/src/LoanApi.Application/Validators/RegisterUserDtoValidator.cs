namespace LoanApi.Application.Validators;

using FluentValidation;
using LoanApi.Application.DTOs.Auth;

public class RegisterUserDtoValidator : AbstractValidator<RegisterUserDto>
{
    public RegisterUserDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(30)
            .Matches("^[a-zA-Z0-9_.]+$").WithMessage("Username may only contain letters, digits, '_' and '.'");
        RuleFor(x => x.Age).InclusiveBetween(18, 100).WithMessage("User must be at least 18 years old.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.MonthlyIncome).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6)
            .WithMessage("Password must be at least 6 characters long.");
    }
}
