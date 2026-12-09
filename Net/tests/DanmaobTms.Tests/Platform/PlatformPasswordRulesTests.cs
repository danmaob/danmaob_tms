using DanmaobTms.Application.Platform;
using Xunit;

namespace DanmaobTms.Tests.Platform;

public sealed class PlatformPasswordRulesTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(128)]
    public void IsValid_LengthWithinTheLimits_ReturnsTrue(int length)
    {
        string password = new string('a', length);
        Assert.True(PlatformPasswordRules.IsValid(password));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    [InlineData(129)]
    public void IsValid_LengthOutsideTheLimits_ReturnsFalse(int length)
    {
        string password = new string('a', length);
        Assert.False(PlatformPasswordRules.IsValid(password));
    }

    [Fact]
    public void Limits_AreSixteenAndOneHundredTwentyEight()
    {
        Assert.Equal(16, PlatformPasswordRules.MinLength);
        Assert.Equal(128, PlatformPasswordRules.MaxLength);
    }
}
