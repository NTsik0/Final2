namespace LoanApi.Tests.Security;

using LoanApi.Infrastructure.Security;
using Xunit;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _sut = new();

    [Fact]
    public void Hash_NeverReturnsThePlainTextPassword()
    {
        var hash = _sut.Hash("P@ssw0rd!");

        Assert.NotEqual("P@ssw0rd!", hash);
        Assert.True(hash.Length > 20);
    }

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        var hash = _sut.Hash("correct-horse-battery-staple");

        Assert.True(_sut.Verify("correct-horse-battery-staple", hash));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        var hash = _sut.Hash("correct-horse-battery-staple");

        Assert.False(_sut.Verify("wrong-password", hash));
    }

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentHashes()
    {
        var hash1 = _sut.Hash("same-password");
        var hash2 = _sut.Hash("same-password");

        // BCrypt salts every hash, so two hashes of the same password must differ...
        Assert.NotEqual(hash1, hash2);
        // ...but both must still verify correctly.
        Assert.True(_sut.Verify("same-password", hash1));
        Assert.True(_sut.Verify("same-password", hash2));
    }
}
