namespace LoanApi.Application.Common.Exceptions;

/// <summary>Maps to HTTP 401 (not authenticated / bad credentials).</summary>
public class UnauthorizedAppException : Exception
{
    public UnauthorizedAppException(string message) : base(message) { }
}
