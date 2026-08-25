namespace LoanApi.Application.Common;

using FluentValidation;
using LoanApi.Application.Common.Exceptions;

/// <summary>
/// Runs a FluentValidation validator and, on failure, throws a ValidationAppException
/// (caught by the global exception middleware and turned into a 400 response).
/// </summary>
public static class ValidationRunner
{
    public static async Task ValidateAndThrowAppExceptionAsync<T>(this IValidator<T> validator, T instance, CancellationToken ct = default)
    {
        var result = await validator.ValidateAsync(instance, ct);
        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new ValidationAppException(errors);
        }
    }
}
