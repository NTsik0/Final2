namespace LoanApi.Tests.Integration;

using System.Net;
using System.Net.Http.Json;
using LoanApi.Application.DTOs.Auth;
using LoanApi.Application.DTOs.Loan;
using LoanApi.Domain.Enums;
using LoanApi.Infrastructure.Persistence;
using Xunit;

public class LoanEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LoanEndpointsTests(CustomWebApplicationFactory factory) => _client = factory.CreateClient();

    private async Task<string> RegisterAndGetTokenAsync(string username)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new RegisterUserDto
        {
            FirstName = "Loan",
            LastName = "Tester",
            Username = username,
            Age = 30,
            Email = $"{username}@example.com",
            MonthlyIncome = 2500,
            Password = "P@ssw0rd!"
        }, JsonDefaults.Options);

        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        return body!.Token;
    }

    private async Task<string> GetAccountantTokenAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginDto { Username = DbSeeder.DefaultAccountantUsername, Password = DbSeeder.DefaultAccountantPassword },
            JsonDefaults.Options);
        var body = await response.Content.ReadFromJsonAsync<AuthResponseDto>(JsonDefaults.Options);
        return body!.Token;
    }

    private static CreateLoanDto SampleLoan() => new()
    {
        LoanType = LoanType.QuickLoan,
        Amount = 750,
        Currency = Currency.GEL,
        LoanPeriodMonths = 6
    };

    [Fact]
    public async Task FullLoanLifecycle_CreateApproveThenAccountantCanStillEdit()
    {
        var userToken = await RegisterAndGetTokenAsync($"loanuser_{Guid.NewGuid():N}"[..24]);
        var accountantToken = await GetAccountantTokenAsync();

        // User creates a loan.
        var createResponse = await _client.PostAuthorizedAsync("/api/loan", userToken, SampleLoan());
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<LoanResponseDto>(JsonDefaults.Options);
        Assert.Equal(LoanStatus.Processing, created!.Status);

        // User can see it in "mine".
        var mineResponse = await _client.GetAuthorizedAsync("/api/loan/mine", userToken);
        Assert.Equal(HttpStatusCode.OK, mineResponse.StatusCode);

        // User can update it while still Processing.
        var updateResponse = await _client.PutAuthorizedAsync($"/api/loan/{created.Id}", userToken, new UpdateLoanDto
        {
            LoanType = LoanType.AutoLoan,
            Amount = 900,
            Currency = Currency.USD,
            LoanPeriodMonths = 12
        });
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        // Accountant approves it.
        var statusResponse = await _client.PatchAuthorizedAsync($"/api/loan/{created.Id}/status", accountantToken,
            new UpdateLoanStatusDto { Status = LoanStatus.Approved });
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);

        // Now the owning User can no longer edit it (status != Processing).
        var blockedUpdate = await _client.PutAuthorizedAsync($"/api/loan/{created.Id}", userToken, new UpdateLoanDto
        {
            LoanType = LoanType.Installment,
            Amount = 100,
            Currency = Currency.GEL,
            LoanPeriodMonths = 3
        });
        Assert.Equal(HttpStatusCode.Forbidden, blockedUpdate.StatusCode);

        // ...but the Accountant still can, regardless of status.
        var accountantEdit = await _client.PutAuthorizedAsync($"/api/loan/{created.Id}", accountantToken, new UpdateLoanDto
        {
            LoanType = LoanType.Installment,
            Amount = 111,
            Currency = Currency.EUR,
            LoanPeriodMonths = 4
        });
        Assert.Equal(HttpStatusCode.OK, accountantEdit.StatusCode);

        // Accountant can delete it too, even though it's Approved.
        var deleteResponse = await _client.DeleteAuthorizedAsync($"/api/loan/{created.Id}", accountantToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Create_AsAccountant_Returns403()
    {
        var accountantToken = await GetAccountantTokenAsync();

        var response = await _client.PostAuthorizedAsync("/api/loan", accountantToken, SampleLoan());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetAllLoans_AsUser_Returns403()
    {
        var userToken = await RegisterAndGetTokenAsync($"nolistuser_{Guid.NewGuid():N}"[..24]);

        var response = await _client.GetAuthorizedAsync("/api/loan", userToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetOtherUsersLoan_AsUser_Returns403()
    {
        var ownerToken = await RegisterAndGetTokenAsync($"owner_{Guid.NewGuid():N}"[..24]);
        var intruderToken = await RegisterAndGetTokenAsync($"intruder_{Guid.NewGuid():N}"[..24]);

        var createResponse = await _client.PostAuthorizedAsync("/api/loan", ownerToken, SampleLoan());
        var created = await createResponse.Content.ReadFromJsonAsync<LoanResponseDto>(JsonDefaults.Options);

        var response = await _client.GetAuthorizedAsync($"/api/loan/{created!.Id}", intruderToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteLoan_AsUser_WhileProcessing_Returns204()
    {
        var userToken = await RegisterAndGetTokenAsync($"deleter_{Guid.NewGuid():N}"[..24]);
        var createResponse = await _client.PostAuthorizedAsync("/api/loan", userToken, SampleLoan());
        var created = await createResponse.Content.ReadFromJsonAsync<LoanResponseDto>(JsonDefaults.Options);

        var deleteResponse = await _client.DeleteAuthorizedAsync($"/api/loan/{created!.Id}", userToken);

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task UpdateStatus_AsUser_Returns403()
    {
        var userToken = await RegisterAndGetTokenAsync($"nostatususer_{Guid.NewGuid():N}"[..24]);
        var createResponse = await _client.PostAuthorizedAsync("/api/loan", userToken, SampleLoan());
        var created = await createResponse.Content.ReadFromJsonAsync<LoanResponseDto>(JsonDefaults.Options);

        var response = await _client.PatchAuthorizedAsync($"/api/loan/{created!.Id}/status", userToken,
            new UpdateLoanStatusDto { Status = LoanStatus.Approved });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
