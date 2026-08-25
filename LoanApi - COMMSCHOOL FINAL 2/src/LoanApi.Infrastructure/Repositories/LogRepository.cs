namespace LoanApi.Infrastructure.Repositories;

using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Domain.Entities;
using LoanApi.Infrastructure.Persistence;

public class LogRepository : ILogRepository
{
    private readonly AppDbContext _db;
    public LogRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(LogEntry entry, CancellationToken ct = default) =>
        await _db.Logs.AddAsync(entry, ct);
}
