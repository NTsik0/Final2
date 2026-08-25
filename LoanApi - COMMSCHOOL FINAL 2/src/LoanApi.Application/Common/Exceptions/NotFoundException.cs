namespace LoanApi.Application.Common.Exceptions;

/// <summary>Maps to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entity, object key)
        : base($"{entity} with id '{key}' was not found.") { }
}
