using DanmaobTms.Application.Identity;
using Xunit;

namespace DanmaobTms.Tests.Identity;

public sealed class PasswordRulesTests
{
    [Theory]
    [InlineData(12)]
    [InlineData(128)]
    public void IsValid_LengthInRange_ReturnsTrue(int length)
    {
        string password = new string('a', length);
        Assert.True(PasswordRules.IsValid(password));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    [InlineData(129)]
    public void IsValid_LengthOutOfRange_ReturnsFalse(int length)
    {
        string password = new string('a', length);
        Assert.False(PasswordRules.IsValid(password));
    }
}
