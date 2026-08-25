namespace LoanApi.Application.Common.Exceptions;

/// <summary>Maps to HTTP 409 (e.g. username already taken).</summary>
public class ConflictAppException : Exception
{
    public ConflictAppException(string message) : base(message) { }
}
