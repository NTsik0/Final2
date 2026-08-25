namespace LoanApi.Application.Interfaces.Repositories;

using LoanApi.Domain.Entities;

public interface ILogRepository
{
    Task AddAsync(LogEntry entry, CancellationToken ct = default);
}
