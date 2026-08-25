namespace LoanApi.Infrastructure.Repositories;

using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db, IUserRepository users, IAccountantRepository accountants,
        ILoanRepository loans, ILogRepository logs)
    {
        _db = db;
        Users = users;
        Accountants = accountants;
        Loans = loans;
        Logs = logs;
    }

    public IUserRepository Users { get; }
    public IAccountantRepository Accountants { get; }
    public ILoanRepository Loans { get; }
    public ILogRepository Logs { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
