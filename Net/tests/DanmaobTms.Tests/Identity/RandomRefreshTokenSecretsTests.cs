using System;
using DanmaobTms.Application.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence.Configurations;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class RandomRefreshTokenSecretsTests
{
    [Fact]
    public void Create_ReturnsValueOf64HexCharacters()
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        RefreshTokenSecret secret = secrets.Create();
        Assert.Equal(64, secret.Value.Length);
        Assert.Matches("^[0-9A-F]{64}$", secret.Value);
    }

    [Fact]
    public void Create_HashIsTheHashOfTheValue()
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        RefreshTokenSecret secret = secrets.Create();
        Assert.Equal(secrets.ComputeHash(secret.Value), secret.Hash);
        Assert.NotEqual(secret.Value, secret.Hash);
    }

    [Fact]
    public void Create_TwoSecrets_HaveDifferentValues()
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        RefreshTokenSecret firstSecret = secrets.Create();
        RefreshTokenSecret secondSecret = secrets.Create();
        Assert.NotEqual(firstSecret.Value, secondSecret.Value);
    }

    [Fact]
    public void ComputeHash_KnownValue_ReturnsItsSha256InUppercaseHex()
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        string hash = secrets.ComputeHash("abc");
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", hash);
    }

    [Fact]
    public void ComputeHash_HasTheLengthOfTheTokenHashColumn()
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        string hash = secrets.ComputeHash("abc");
        Assert.Equal(RefreshTokenConfiguration.TokenHashMaxLength, hash.Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ComputeHash_BlankValue_ThrowsArgumentException(string value)
    {
        RandomRefreshTokenSecrets secrets = new RandomRefreshTokenSecrets();
        ArgumentException exception = Assert.Throws<ArgumentException>(() => secrets.ComputeHash(value));
        Assert.Equal("value", exception.ParamName);
        Assert.StartsWith("A refresh token value cannot be empty.", exception.Message);
    }
}
