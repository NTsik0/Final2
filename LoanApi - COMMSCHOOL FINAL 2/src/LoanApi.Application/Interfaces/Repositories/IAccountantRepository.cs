namespace LoanApi.Application.Interfaces.Repositories;

using LoanApi.Domain.Entities;

public interface IAccountantRepository
{
    Task<Accountant?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<Accountant?> GetByIdAsync(int id, CancellationToken ct = default);
}
