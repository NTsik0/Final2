namespace LoanApi.Application.Validators;

using FluentValidation;
using LoanApi.Application.DTOs.User;

public class SetUserBlockedDtoValidator : AbstractValidator<SetUserBlockedDto>
{
    public SetUserBlockedDtoValidator()
    {
        RuleFor(x => x.BlockDurationHours)
            .GreaterThan(0)
            .When(x => x.BlockDurationHours.HasValue);
    }
}
