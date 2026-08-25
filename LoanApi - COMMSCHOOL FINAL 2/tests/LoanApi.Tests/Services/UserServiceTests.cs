namespace LoanApi.Tests.Services;

using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.User;
using LoanApi.Application.Services;
using LoanApi.Application.Validators;
using LoanApi.Domain.Entities;
using LoanApi.Infrastructure.Persistence;
using LoanApi.Tests.TestHelpers;
using Xunit;

public class UserServiceTests
{
    private static (UserService sut, AppDbContext db, FakeCurrentUserService currentUser) CreateSut()
    {
        var db = TestDbContextFactory.CreateInMemoryDb();
        var uow = TestDbContextFactory.CreateUnitOfWork(db);
        var currentUser = new FakeCurrentUserService();

        var sut = new UserService(
            uow,
            currentUser,
            new NoOpAppLogger(),
            new UpdateUserDtoValidator(),
            new SetUserBlockedDtoValidator());

        return (sut, db, currentUser);
    }

    private static User SeedUser(AppDbContext db, string username = "alice")
    {
        var user = new User
        {
            FirstName = "Alice",
            LastName = "Smith",
            Username = username,
            Age = 30,
            Email = $"{username}@example.com",
            MonthlyIncome = 1500,
            PasswordHash = "hash"
        };
        db.Users.Add(user);
        db.SaveChanges();
        return user;
    }

    [Fact]
    public async Task GetByIdAsync_OwnRecord_ReturnsUser()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db);
        currentUser.UserId = user.Id;
        currentUser.Role = LoanApi.Domain.Enums.UserRole.User;

        var result = await sut.GetByIdAsync(user.Id);

        Assert.Equal(user.Username, result.Username);
    }

    [Fact]
    public async Task GetByIdAsync_OtherUsersRecordAsUser_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db, "bob");
        currentUser.UserId = 999;
        currentUser.Role = LoanApi.Domain.Enums.UserRole.User;

        await Assert.ThrowsAsync<ForbiddenAppException>(() => sut.GetByIdAsync(user.Id));
    }

    [Fact]
    public async Task GetByIdAsync_AsAccountant_CanReadAnyUser()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db, "carol");
        currentUser.UserId = 1;
        currentUser.Role = LoanApi.Domain.Enums.UserRole.Accountant;

        var result = await sut.GetByIdAsync(user.Id);

        Assert.Equal(user.Username, result.Username);
    }

    [Fact]
    public async Task SetBlockedAsync_AsAccountant_BlocksUser()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db, "dave");
        currentUser.UserId = 1;
        currentUser.Role = LoanApi.Domain.Enums.UserRole.Accountant;

        var result = await sut.SetBlockedAsync(user.Id, new SetUserBlockedDto { IsBlocked = true, BlockDurationHours = 24 });

        Assert.True(result.IsBlocked);
    }

    [Fact]
    public async Task SetBlockedAsync_AsUser_ThrowsForbidden()
    {
        var (sut, db, currentUser) = CreateSut();
        var user = SeedUser(db, "eve");
        currentUser.UserId = user.Id;
        currentUser.Role = LoanApi.Domain.Enums.UserRole.User;

        await Assert.ThrowsAsync<ForbiddenAppException>(() =>
            sut.SetBlockedAsync(user.Id, new SetUserBlockedDto { IsBlocked = true }));
    }
}
