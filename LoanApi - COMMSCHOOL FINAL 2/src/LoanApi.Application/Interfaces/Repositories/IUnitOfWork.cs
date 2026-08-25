namespace LoanApi.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IAccountantRepository Accountants { get; }
    ILoanRepository Loans { get; }
    ILogRepository Logs { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
