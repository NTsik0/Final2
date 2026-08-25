namespace LoanApi.Tests.Integration;

using System.Net;
using System.Net.Http.Json;
using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.DTOs.Loan;
using LoanApi.Application.DTOs.User;
using LoanApi.Domain.Enums;
using LoanApi.Infrastructure.Persistence;
using Xunit;

public class UserAuthorizationEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public UserAuthorizationEndpointsTests(CustomWebApplicationFactory factory) => _client = factory.CreateClient();

    private async Task<(string Token, int Id)> RegisterAsync(string username)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterUserDto
        {
            FirstName = "Auth",
            LastName = "Tester",
            Username = username,
            Age = 26,
            Email = $"{username}@example.com",
            MonthlyIncome = 1300,
            Password = "P@ssw0rd!"
        }, JsonDefaults.Options);

        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        return (body!.Token, body.UserId);
    }

    private async Task<string> GetAccountantTokenAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { Username = DbSeeder.DefaultAccountantUsername, Password = DbSeeder.DefaultAccountantPassword },
            JsonDefaults.Options);
        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        return body!.Token;
    }

    [Fact]
    public async Task GetUserById_AsSelf_Returns200()
    {
        var (token, id) = await RegisterAsync($"selfview_{Guid.NewGuid():N}"[..20]);

        var response = await _client.GetAuthorizedAsync($"/api/user/{id}", token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetUserById_AsOtherUser_Returns403()
    {
        var (_, targetId) = await RegisterAsync($"target_{Guid.NewGuid():N}"[..20]);
        var (intruderToken, _) = await RegisterAsync($"peeker_{Guid.NewGuid():N}"[..20]);

        var response = await _client.GetAuthorizedAsync($"/api/user/{targetId}", intruderToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetAllUsers_AsUser_Returns403_AsAccountant_Returns200()
    {
        var (userToken, _) = await RegisterAsync($"listcheck_{Guid.NewGuid():N}"[..20]);
        var accountantToken = await GetAccountantTokenAsync();

        var forbidden = await _client.GetAuthorizedAsync("/api/user", userToken);
        var allowed = await _client.GetAuthorizedAsync("/api/user", accountantToken);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
    }

    [Fact]
    public async Task BlockedUser_CannotCreateLoan()
    {
        var (userToken, userId) = await RegisterAsync($"blockme_{Guid.NewGuid():N}"[..20]);
        var accountantToken = await GetAccountantTokenAsync();

        var blockResponse = await _client.PatchAuthorizedAsync($"/api/user/{userId}/block", accountantToken,
            new SetUserBlockedDto { IsBlocked = true, BlockDurationHours = 24 });
        Assert.Equal(HttpStatusCode.OK, blockResponse.StatusCode);

        var createResponse = await _client.PostAuthorizedAsync("/api/loan", userToken, new CreateLoanDto
        {
            LoanType = LoanType.QuickLoan,
            Amount = 300,
            Currency = Currency.GEL,
            LoanPeriodMonths = 3
        });

        Assert.Equal(HttpStatusCode.Forbidden, createResponse.StatusCode);
    }

    [Fact]
    public async Task SetBlocked_AsUser_Returns403()
    {
        var (userToken, userId) = await RegisterAsync($"selfblock_{Guid.NewGuid():N}"[..20]);

        var response = await _client.PatchAuthorizedAsync($"/api/user/{userId}/block", userToken,
            new SetUserBlockedDto { IsBlocked = true });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
