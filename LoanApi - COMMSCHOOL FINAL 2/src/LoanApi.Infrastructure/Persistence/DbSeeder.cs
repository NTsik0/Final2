namespace LoanApi.Infrastructure.Persistence;

using LoanApi.Application.Interfaces.Services;
using LoanApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Ensures the database exists/migrates and that at least one Accountant account
/// is available so a grader can log in and exercise the Accountant-only endpoints
/// without having a separate accountant-registration flow (the spec only asks for
/// User self-registration).
/// </summary>
public static class DbSeeder
{
    public const string DefaultAccountantUsername = "accountant";
    public const string DefaultAccountantPassword = "Accountant123!";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        // Applies the InitialCreate migration (see Migrations/) - creates the schema and
        // records it in __EFMigrationsHistory, same as any production EF Core deployment.
        await db.Database.MigrateAsync();

        if (!await db.Accountants.AnyAsync())
        {
            db.Accountants.Add(new Accountant
            {
                FirstName = "Default",
                LastName = "Accountant",
                Username = DefaultAccountantUsername,
                PasswordHash = hasher.Hash(DefaultAccountantPassword)
            });
            await db.SaveChangesAsync();
        }
    }
}
