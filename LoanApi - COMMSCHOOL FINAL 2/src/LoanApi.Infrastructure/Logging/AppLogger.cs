namespace LoanApi.Infrastructure.Logging;

using LoanApi.Application.Interfaces.Services;
using LoanApi.Domain.Entities;
using LoanApi.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// Persists application events to the database (Logs table) and mirrors them into the
/// standard .NET logging pipeline (which is wired to Serilog -> console + rolling file).
/// A fresh DI scope/DbContext is used per write so logging never gets rolled back together
/// with the ambient unit-of-work transaction it is describing.
/// </summary>
public class AppLogger : IAppLogger
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppLogger> _frameworkLogger;

    public AppLogger(IServiceScopeFactory scopeFactory, ILogger<AppLogger> frameworkLogger)
    {
        _scopeFactory = scopeFactory;
        _frameworkLogger = frameworkLogger;
    }

    public Task LogInformationAsync(string message, int? actorId = null, string? actorRole = null, string? source = null)
    {
        _frameworkLogger.LogInformation("{Message} (actor {ActorId}/{ActorRole}, {Source})", message, actorId, actorRole, source);
        return PersistAsync("Information", message, actorId, actorRole, source, null);
    }

    public Task LogWarningAsync(string message, int? actorId = null, string? actorRole = null, string? source = null)
    {
        _frameworkLogger.LogWarning("{Message} (actor {ActorId}/{ActorRole}, {Source})", message, actorId, actorRole, source);
        return PersistAsync("Warning", message, actorId, actorRole, source, null);
    }

    public Task LogErrorAsync(string message, Exception? exception = null, int? actorId = null, string? actorRole = null, string? source = null)
    {
        _frameworkLogger.LogError(exception, "{Message} (actor {ActorId}/{ActorRole}, {Source})", message, actorId, actorRole, source);
        return PersistAsync("Error", message, actorId, actorRole, source, exception?.ToString());
    }

    private async Task PersistAsync(string level, string message, int? actorId, string? actorRole, string? source, string? exception)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Logs.Add(new LogEntry
            {
                Level = level,
                Message = message,
                Source = source,
                ActorId = actorId,
                ActorRole = actorRole,
                Exception = exception
            });
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Logging must never crash the request pipeline.
            _frameworkLogger.LogError(ex, "Failed to persist log entry to the database.");
        }
    }
}
