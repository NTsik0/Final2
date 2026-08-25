namespace LoanApi.Tests.Security;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using LoanApi.Domain.Enums;
using LoanApi.Infrastructure.Security;
using Microsoft.Extensions.Options;
using Xunit;

public class JwtTokenServiceTests
{
    private static JwtTokenService CreateSut(int expiryMinutes = 60) => new(Options.Create(new JwtOptions
    {
        Issuer = "LoanApi.Tests",
        Audience = "LoanApi.Tests.Client",
        SigningKey = "unit_test_signing_key_at_least_32_characters!",
        ExpiryMinutes = expiryMinutes
    }));

    [Fact]
    public void GenerateToken_ProducesTokenWithExpectedClaims()
    {
        var sut = CreateSut();

        var (token, expiresAtUtc) = sut.GenerateToken(42, "johndoe", UserRole.User);

        Assert.False(string.IsNullOrWhiteSpace(token));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("42", jwt.Claims.First(c => c.Type == ClaimTypes.NameIdentifier || c.Type == JwtRegisteredClaimNames.Sub).Value);
        Assert.Equal("johndoe", jwt.Claims.First(c => c.Type == ClaimTypes.Name).Value);
        Assert.Equal("User", jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal("LoanApi.Tests", jwt.Issuer);
        Assert.True(expiresAtUtc > DateTime.UtcNow);
    }

    [Fact]
    public void GenerateToken_AccountantRole_IncludesAccountantRoleClaim()
    {
        var sut = CreateSut();

        var (token, _) = sut.GenerateToken(1, "accountant", UserRole.Accountant);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("Accountant", jwt.Claims.First(c => c.Type == ClaimTypes.Role).Value);
    }

    [Fact]
    public void GenerateToken_RespectsConfiguredExpiry()
    {
        var sut = CreateSut(expiryMinutes: 5);

        var (_, expiresAtUtc) = sut.GenerateToken(1, "user", UserRole.User);

        var delta = expiresAtUtc - DateTime.UtcNow;
        Assert.InRange(delta.TotalMinutes, 4.5, 5.5);
    }

    [Fact]
    public void GenerateToken_DifferentCalls_ProduceDifferentJtiClaims()
    {
        var sut = CreateSut();

        var (tokenA, _) = sut.GenerateToken(1, "user", UserRole.User);
        var (tokenB, _) = sut.GenerateToken(1, "user", UserRole.User);

        var jtiA = new JwtSecurityTokenHandler().ReadJwtToken(tokenA).Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
        var jtiB = new JwtSecurityTokenHandler().ReadJwtToken(tokenB).Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value;

        Assert.NotEqual(jtiA, jtiB);
    }
}
