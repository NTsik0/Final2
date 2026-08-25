namespace LoanApi.Tests.Integration;

using System.Net;
using System.Net.Http.Json;
using LoanApi.Application.DTOs.Auth;
using LoanApi.Infrastructure.Persistence;
using Xunit;

public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(CustomWebApplicationFactory factory) => _client = factory.CreateClient();

    private static RegisterUserDto NewUserDto(string username) => new()
    {
        FirstName = "Integration",
        LastName = "Test",
        Username = username,
        Age = 27,
        Email = $"{username}@example.com",
        MonthlyIncome = 1800,
        Password = "P@ssw0rd!"
    };

    [Fact]
    public async Task Register_ValidUser_Returns201WithToken()
    {
        var username = $"itest_{Guid.NewGuid():N}"[..20];

        var response = await _client.PostAsJsonAsync("/api/auth/register", NewUserDto(username), JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        Assert.Equal("User", body.Role);
    }

    [Fact]
    public async Task Register_DuplicateUsername_Returns409()
    {
        var username = $"dup_{Guid.NewGuid():N}"[..20];
        await _client.PostAsJsonAsync("/api/auth/register", NewUserDto(username), JsonDefaults.Options);

        var response = await _client.PostAsJsonAsync("/api/auth/register", NewUserDto(username), JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Register_InvalidAge_Returns400WithFieldErrors()
    {
        var dto = NewUserDto($"young_{Guid.NewGuid():N}"[..20]);
        dto.Age = 12;

        var response = await _client.PostAsJsonAsync("/api/auth/register", dto, JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Age", body);
    }

    [Fact]
    public async Task Login_CorrectCredentials_Returns200WithToken()
    {
        var username = $"login_{Guid.NewGuid():N}"[..20];
        await _client.PostAsJsonAsync("/api/auth/register", NewUserDto(username), JsonDefaults.Options);

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { Username = username, Password = "P@ssw0rd!" }, JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        var username = $"badpw_{Guid.NewGuid():N}"[..20];
        await _client.PostAsJsonAsync("/api/auth/register", NewUserDto(username), JsonDefaults.Options);

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { Username = username, Password = "wrong-password" }, JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_AsSeededAccountant_Returns200WithAccountantRole()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { Username = DbSeeder.DefaultAccountantUsername, Password = DbSeeder.DefaultAccountantPassword },
            JsonDefaults.Options);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        Assert.Equal("Accountant", body!.Role);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_Returns401()
    {
        var response = await _client.GetAsync("/api/loan/mine");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
