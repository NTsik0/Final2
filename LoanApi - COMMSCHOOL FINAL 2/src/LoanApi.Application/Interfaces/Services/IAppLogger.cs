namespace LoanApi.Application.Interfaces.Services;

/// <summary>Application-level event logger; implementations persist to DB (and may also log to a file/console sink).</summary>
public interface IAppLogger
{
    Task LogInformationAsync(string message, int? actorId = null, string? actorRole = null, string? source = null);
    Task LogWarningAsync(string message, int? actorId = null, string? actorRole = null, string? source = null);
    Task LogErrorAsync(string message, Exception? exception = null, int? actorId = null, string? actorRole = null, string? source = null);
}
