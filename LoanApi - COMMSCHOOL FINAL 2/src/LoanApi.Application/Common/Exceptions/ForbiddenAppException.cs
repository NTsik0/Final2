namespace LoanApi.Application.Common.Exceptions;

/// <summary>Maps to HTTP 403 (authenticated, but not allowed to do this).</summary>
public class ForbiddenAppException : Exception
{
    public ForbiddenAppException(string message) : base(message) { }
}
