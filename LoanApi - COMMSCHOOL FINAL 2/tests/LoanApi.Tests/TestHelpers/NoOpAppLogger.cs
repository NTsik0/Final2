namespace LoanApi.Tests.TestHelpers;

using LoanApi.Application.Interfaces.Services;

public class NoOpAppLogger : IAppLogger
{
    public Task LogInformationAsync(string message, int? actorId = null, string? actorRole = null, string? source = null) => Task.CompletedTask;
    public Task LogWarningAsync(string message, int? actorId = null, string? actorRole = null, string? source = null) => Task.CompletedTask;
    public Task LogErrorAsync(string message, Exception? exception = null, int? actorId = null, string? actorRole = null, string? source = null) => Task.CompletedTask;
}
