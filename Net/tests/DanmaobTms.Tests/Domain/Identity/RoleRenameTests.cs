using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class RoleRenameTests
{
    private static readonly Guid TenantA = Guid.Parse("9e0f1a2b-3c4d-4e5f-8a6b-7c8d9e0f1a2b");

    [Fact]
    public void Rename_ValidName_TrimsTheName()
    {
        Role role = new Role(TenantA, "Trafico", false);
        role.Rename("  Trafico local  ");
        Assert.Equal("Trafico local", role.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_BlankName_ThrowsArgumentExceptionAndKeepsTheName(string name)
    {
        Role role = new Role(TenantA, "Trafico", false);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => role.Rename(name));
        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("A role requires a name.", exception.Message);
        Assert.Equal("Trafico", role.Name);
    }

    [Fact]
    public void Rename_SystemRole_ThrowsInvalidOperationExceptionAndKeepsTheName()
    {
        Role role = new Role(TenantA, "Administrador", true);
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => role.Rename("Jefe"));
        Assert.Equal("The system role cannot be renamed.", exception.Message);
        Assert.Equal("Administrador", role.Name);
    }
}
