namespace LoanApi.Tests.TestHelpers;

using LoanApi.Application.Interfaces.Repositories;
using LoanApi.Infrastructure.Persistence;
using LoanApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

public static class TestDbContextFactory
{
    public static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    public static IUnitOfWork CreateUnitOfWork(AppDbContext db)
    {
        var users = new UserRepository(db);
        var accountants = new AccountantRepository(db);
        var loans = new LoanRepository(db);
        var logs = new LogRepository(db);
        return new UnitOfWork(db, users, accountants, loans, logs);
    }
}
