namespace LoanApi.Tests.Services;

using FluentValidation;
using LoanApi.Application.Common.Exceptions;
using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.Services;
using LoanApi.Application.Validators;
using LoanApi.Domain.Enums;
using LoanApi.Infrastructure.Security;
using LoanApi.Tests.TestHelpers;
using Microsoft.Extensions.Options;
using Xunit;

public class AuthServiceTests
{
    private static AuthService CreateSut(out LoanApi.Infrastructure.Persistence.AppDbContext db)
    {
        db = TestDbContextFactory.CreateInMemoryDb();
        var uow = TestDbContextFactory.CreateUnitOfWork(db);
        var hasher = new BCryptPasswordHasher();
        var tokenService = new JwtTokenService(Options.Create(new JwtOptions
        {
            Issuer = "test",
            Audience = "test",
            SigningKey = "unit_test_signing_key_at_least_32_characters!",
            ExpiryMinutes = 60
        }));

        return new AuthService(
            uow,
            hasher,
            tokenService,
            new NoOpAppLogger(),
            new RegisterUserDtoValidator(),
            new LoginDtoValidator());
    }

    private static RegisterUserDto ValidRegisterDto(string username = "johndoe") => new()
    {
        FirstName = "John",
        LastName = "Doe",
        Username = username,
        Age = 25,
        Email = $"{username}@example.com",
        MonthlyIncome = 2000,
        Password = "P@ssw0rd"
    };

    [Fact]
    public async Task RegisterAsync_ValidDto_CreatesUserAndReturnsToken()
    {
        var sut = CreateSut(out _);

        var result = await sut.RegisterAsync(ValidRegisterDto());

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal(UserRole.User.ToString(), result.Role);
        Assert.True(result.UserId > 0);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_ThrowsConflict()
    {
        var sut = CreateSut(out _);
        await sut.RegisterAsync(ValidRegisterDto("duplicate"));

        await Assert.ThrowsAsync<ConflictAppException>(() => sut.RegisterAsync(ValidRegisterDto("duplicate")));
    }

    [Fact]
    public async Task RegisterAsync_InvalidDto_ThrowsValidationException()
    {
        var sut = CreateSut(out _);
        var dto = ValidRegisterDto();
        dto.Age = 10; // below minimum age

        await Assert.ThrowsAsync<ValidationAppException>(() => sut.RegisterAsync(dto));
    }

    [Fact]
    public async Task LoginAsync_CorrectCredentials_ReturnsToken()
    {
        var sut = CreateSut(out _);
        await sut.RegisterAsync(ValidRegisterDto("loginuser"));

        var result = await sut.LoginAsync(new LoginDto { Username = "loginuser", Password = "P@ssw0rd" });

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsUnauthorized()
    {
        var sut = CreateSut(out _);
        await sut.RegisterAsync(ValidRegisterDto("wrongpass"));

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            sut.LoginAsync(new LoginDto { Username = "wrongpass", Password = "totally-wrong" }));
    }

    [Fact]
    public async Task LoginAsync_UnknownUsername_ThrowsUnauthorized()
    {
        var sut = CreateSut(out _);

        await Assert.ThrowsAsync<UnauthorizedAppException>(() =>
            sut.LoginAsync(new LoginDto { Username = "nobody", Password = "whatever" }));
    }
}
