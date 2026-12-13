using DanmaobTms.Domain.Authorization;
using Xunit;

namespace DanmaobTms.Tests.Domain.Authorization;

public sealed class PlatformPermissionsTests
{
    [Fact]
    public void All_Read_HasTheTwoPlatformPermissions()
    {
        Assert.Equal(2, PlatformPermissions.All.Count);
        Assert.Contains("Platform.Tenants.Manage", PlatformPermissions.All);
        Assert.Contains("Platform.Audit.Read", PlatformPermissions.All);
    }

    [Fact]
    public void All_Read_HasNoCompanyPermission()
    {
        foreach (string permission in PlatformPermissions.All)
        {
            Assert.DoesNotContain(permission, Permissions.All);
        }
    }
}
