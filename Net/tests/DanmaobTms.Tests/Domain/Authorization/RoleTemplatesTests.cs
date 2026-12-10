using System.Collections.Generic;
using System.Linq;
using DanmaobTms.Domain.Authorization;
using Xunit;

namespace DanmaobTms.Tests.Domain.Authorization;

public sealed class RoleTemplatesTests
{
    [Fact]
    public void AdministratorName_IsAdministrador()
    {
        Assert.Equal("Administrador", RoleTemplates.AdministratorName);
    }

    [Fact]
    public void All_HasTheSixTemplatesInOrder()
    {
        List<string> names = RoleTemplates.All.Select(template => template.Name).ToList();
        Assert.Equal(new List<string> { "Tr\u00e1fico", "Monitorista", "Facturaci\u00f3n", "Cobranza", "Liquidaciones", "Consulta" }, names);
    }

    [Theory]
    [InlineData(RoleTemplates.TrafficName, 17)]
    [InlineData(RoleTemplates.MonitorName, 6)]
    [InlineData(RoleTemplates.BillingName, 11)]
    [InlineData(RoleTemplates.CollectionsName, 10)]
    [InlineData(RoleTemplates.SettlementsName, 13)]
    [InlineData(RoleTemplates.ViewerName, 16)]
    public void Template_HasItsNumberOfDistinctPermissions(string name, int count)
    {
        RoleTemplate template = RoleTemplates.All.Single(candidate => candidate.Name == name);
        Assert.Equal(count, template.PermissionCodes.Count);
        Assert.Equal(count, template.PermissionCodes.Distinct().Count());
    }

    [Fact]
    public void All_UsesOnlyCodesOfTheCatalog()
    {
        Assert.All(RoleTemplates.All, template => Assert.All(template.PermissionCodes, code => Assert.Contains(code, Permissions.All)));
    }

    [Theory]
    [InlineData(Permissions.CompanyEdit)]
    [InlineData(Permissions.BranchesManage)]
    [InlineData(Permissions.UsersView)]
    [InlineData(Permissions.UsersManage)]
    [InlineData(Permissions.RolesView)]
    [InlineData(Permissions.RolesManage)]
    [InlineData(Permissions.AuditView)]
    [InlineData(Permissions.RatesManage)]
    [InlineData(Permissions.OrdersChangePrice)]
    [InlineData(Permissions.TripsDispatchWithExpiredDocument)]
    [InlineData(Permissions.FiscalSettingsManage)]
    [InlineData(Permissions.CreditAuthorizeException)]
    [InlineData(Permissions.SettlementsApprove)]
    public void AdministratorOnlyPermission_IsInNoTemplate(string code)
    {
        Assert.DoesNotContain(RoleTemplates.All, template => template.PermissionCodes.Contains(code));
    }

    [Fact]
    public void Billing_CanStampAndCancel()
    {
        RoleTemplate billing = RoleTemplates.All.Single(candidate => candidate.Name == RoleTemplates.BillingName);
        Assert.Contains(Permissions.InvoicesStamp, billing.PermissionCodes);
        Assert.Contains(Permissions.InvoicesCancel, billing.PermissionCodes);
    }

    [Fact]
    public void Viewer_HasOnlyViewPermissions()
    {
        RoleTemplate viewer = RoleTemplates.All.Single(candidate => candidate.Name == RoleTemplates.ViewerName);
        Assert.All(viewer.PermissionCodes, code => Assert.EndsWith(".View", code));
    }
}
