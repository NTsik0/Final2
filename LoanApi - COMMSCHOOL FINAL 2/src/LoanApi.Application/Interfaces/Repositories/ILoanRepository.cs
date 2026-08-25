namespace LoanApi.Application.Interfaces.Repositories;

using LoanApi.Domain.Entities;

public interface ILoanRepository
{
    Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Loan>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task AddAsync(Loan loan, CancellationToken ct = default);
    void Update(Loan loan);
    void Remove(Loan loan);
}
