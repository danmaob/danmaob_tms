using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class UserRenameTests
{
    private static readonly Guid AccountA = Guid.Parse("4d5e6f7a-8b9c-4d0e-9f1a-2b3c4d5e6f70");

    [Fact]
    public void Rename_ValidName_TrimsTheName()
    {
        User user = new User(AccountA, "ana@example.com", "Ana");
        user.Rename("  Ana Lopez  ");
        Assert.Equal("Ana Lopez", user.DisplayName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_BlankName_ThrowsArgumentExceptionAndKeepsTheName(string displayName)
    {
        User user = new User(AccountA, "ana@example.com", "Ana");
        ArgumentException exception = Assert.Throws<ArgumentException>(() => user.Rename(displayName));
        Assert.Equal("displayName", exception.ParamName);
        Assert.StartsWith("A user requires a display name.", exception.Message);
        Assert.Equal("Ana", user.DisplayName);
    }
}
