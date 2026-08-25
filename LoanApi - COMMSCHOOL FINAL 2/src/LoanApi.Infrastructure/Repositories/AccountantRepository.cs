namespace LoanApi.Infrastructure.Repositories;

using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Domain.Entities;
using LoanApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class AccountantRepository : IAccountantRepository
{
    private readonly AppDbContext _db;
    public AccountantRepository(AppDbContext db) => _db = db;

    public Task<Accountant?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        _db.Accountants.FirstOrDefaultAsync(a => a.Username == username, ct);

    public Task<Accountant?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _db.Accountants.FirstOrDefaultAsync(a => a.Id == id, ct);
}
