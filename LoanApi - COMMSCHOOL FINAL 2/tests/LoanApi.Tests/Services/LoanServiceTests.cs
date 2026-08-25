namespace LoanApi.Tests.Services;

using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.Services;
using LoanApi.Application.Validators;
using LoanApi.Domain.Entities;
using LoanApi.Domain.Enums;
using LoanApi.Infrastructure.Persistence;
using LoanApi.Tests.TestHelpers;
using Xunit;

public class LoanServiceTests
{
    private static (LoanService sut, AppDbContext db, FakeCurrentUserService currentUser) CreateSut()
    {
        var db = TestDbContextFactory.CreateInMemoryDb();
        var uow = TestDbContextFactory.CreateUnitOfWork(db);
        var currentUser = new FakeCurrentUserService();

        var sut = new LoanService(
            uow,
            currentUser,
            new NoOpAppLogger(),
            new CreateLoanDtoValidator(),
            new UpdateLoanDtoValidator(),
            new UpdateLoanStatusDtoValidator());

        return (sut, db, currentUser);
    }

    private static User SeedUser(AppDbContext db, bool isBlocked = false)
    {
        var user = new User
        {
            FirstName = "Test",
            LastName = "User",
            Username = $"user{Guid.NewGuid():N}",
            Age = 28,
            Email = "user@example.com",
            MonthlyIncome = 1000,
            PasswordHash = "hash",
            IsBlocked = isBlocked
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    private static CreateLoanDto ValidCreateDto() => new()
    {
        LoanType = LoanType.QuickLoan,
        Amount = 500,
        Currency = Currency.GEL,
        LoanPeriodMonths = 6
    };

    [Fact]
    public async Task CreateAsync_ActiveUser_CreatesLoanInProcessingStatus()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;

        var result = await sut.CreateAsync(ValidCreateDto());

        Assert.Equal(LoanStatus.Processing, result.Status);
        Assert.Equal(user.Id, result.UserId);
    }

    [Fact]
    public async Task CreateAsync_BlockedUser_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db, isBlocked: true);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;

        await Assert.ThrowsAsync<ForbiddenAppException>(() => sut.CreateAsync(ValidCreateDto()));
    }

    [Fact]
    public async Task UpdateAsync_OwnerWhileProcessing_Succeeds()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        var updated = await sut.UpdateAsync(created.Id, new UpdateLoanDto
        {
            LoanType = LoanType.AutoLoan,
            Amount = 999,
            Currency = Currency.USD,
            LoanPeriodMonths = 12
        });

        Assert.Equal(999, updated.Amount);
        Assert.Equal(LoanType.AutoLoan, updated.LoanType);
    }

    [Fact]
    public async Task UpdateAsync_OwnerAfterApproved_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        currentUser.Role = UserRole.Accountant;
        currentUser.UserId = 1;
        await sut.UpdateStatusAsync(created.Id, new UpdateLoanStatusDto { Status = LoanStatus.Approved });

        currentUser.Role = UserRole.User;
        currentUser.UserId = user.Id;
        await Assert.ThrowsAsync<ForbiddenAppException>(() => sut.UpdateAsync(created.Id, new UpdateLoanDto
        {
            LoanType = LoanType.AutoLoan,
            Amount = 100,
            Currency = Currency.GEL,
            LoanPeriodMonths = 3
        }));
    }

    [Fact]
    public async Task UpdateAsync_AccountantCanEditRegardlessOfStatus()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        currentUser.Role = UserRole.Accountant;
        currentUser.UserId = 1;
        await sut.UpdateStatusAsync(created.Id, new UpdateLoanStatusDto { Status = LoanStatus.Approved });

        var updated = await sut.UpdateAsync(created.Id, new UpdateLoanDto
        {
            LoanType = LoanType.Installment,
            Amount = 250,
            Currency = Currency.EUR,
            LoanPeriodMonths = 9
        });

        Assert.Equal(250, updated.Amount);
    }

    [Fact]
    public async Task DeleteAsync_NonOwnerUser_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var owner = SeedUser(db);
        currentUser.UserId = owner.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        currentUser.UserId = owner.Id + 999;
        await Assert.ThrowsAsync<ForbiddenAppException>(() => sut.DeleteAsync(created.Id));
    }

    [Fact]
    public async Task UpdateStatusAsync_AsUser_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            sut.UpdateStatusAsync(created.Id, new UpdateLoanStatusDto { Status = LoanStatus.Approved }));
    }

    [Fact]
    public async Task UpdateStatusAsync_AsAccountant_Succeeds()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = UserRole.User;
        var created = await sut.CreateAsync(ValidCreateDto());

        currentUser.Role = UserRole.Accountant;
        currentUser.UserId = 1;
        var result = await sut.UpdateStatusAsync(created.Id, new UpdateLoanStatusDto { Status = LoanStatus.Rejected });

        Assert.Equal(LoanStatus.Rejected, result.Status);
    }
}
