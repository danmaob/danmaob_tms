using System;
using DanmaobTms.Domain.Identity;
using Xunit;

namespace DanmaobTms.Tests.Domain.Identity;

public sealed class RoleTests
{
    private static readonly Guid TenantA = Guid.Parse("9e0f1a2b-3c4d-4e5f-8a6b-7c8d9e0f1a2b");

    [Fact]
    public void Constructor_ValidData_TrimsNameAndKeepsSystemFlag()
    {
        Role role = new Role(TenantA, "  Administrador de la empresa  ", true);

        Assert.Equal(TenantA, role.TenantId);
        Assert.Equal("Administrador de la empresa", role.Name);
        Assert.True(role.IsSystem);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankName_ThrowsArgumentException(string name)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Role(TenantA, name, false));

        Assert.Equal("name", exception.ParamName);
        Assert.StartsWith("A role requires a name.", exception.Message);
    }

    [Fact]
    public void Constructor_EmptyTenant_ThrowsArgumentException()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new Role(Guid.Empty, "Trafico", false));

        Assert.Equal("tenantId", exception.ParamName);
        Assert.StartsWith("A company entity requires a tenant id.", exception.Message);
    }
}
