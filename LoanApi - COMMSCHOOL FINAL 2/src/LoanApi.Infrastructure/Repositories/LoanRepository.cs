namespace LoanApi.Infrastructure.Repositories;

using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Domain.Entities;
using LoanApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class LoanRepository : ILoanRepository
{
    private readonly AppDbContext _db;
    public LoanRepository(AppDbContext db) => _db = db;

    public Task<Loan?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Loans.FirstOrDefaultAsync(l => l.Id == id, ct);

    public async Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Loans.AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<Loan>> GetByUserIdAsync(int userId, CancellationToken ct = default) =>
        await _db.Loans.AsNoTracking().Where(l => l.UserId == userId).ToListAsync(ct);

    public async Task AddAsync(Loan loan, CancellationToken ct = default) =>
        await _db.Loans.AddAsync(loan, ct);

    public void Update(Loan loan) => _db.Loans.Update(loan);

    public void Remove(Loan loan) => _db.Loans.Remove(loan);
}
