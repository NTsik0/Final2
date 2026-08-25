namespace LoanApi.Application.Common.Exceptions;

/// <summary>Maps to HTTP 400. Carries field-level validation errors.</summary>
public class ValidationAppException : Exception
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public ValidationAppException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public ValidationAppException(string field, string error)
        : this(new Dictionary<string, string[]> { { field, new[] { error } } }) { }
}
