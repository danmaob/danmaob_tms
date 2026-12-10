using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DanmaobTms.Domain.Authorization;
using Xunit;

namespace DanmaobTms.Tests.Domain.Authorization;

public sealed class PermissionsTests
{
    [Fact]
    public void All_HasFiftyCodes()
    {
        Assert.Equal(50, Permissions.All.Count);
    }

    [Fact]
    public void All_HasNoRepeatedCode()
    {
        int distinctCount = Permissions.All.Distinct().Count();
        Assert.Equal(Permissions.All.Count, distinctCount);
    }

    [Fact]
    public void All_EveryCodeIsModuleDotAction()
    {
        Assert.All(Permissions.All, code => Assert.Matches("^[A-Z][A-Za-z]+[.][A-Z][A-Za-z]+$", code));
    }

    [Fact]
    public void All_ListsEveryConstantOfTheCatalog()
    {
        List<string> constants = typeof(Permissions).GetFields(BindingFlags.Public | BindingFlags.Static).Where(field => field.IsLiteral).Select(field => field.GetRawConstantValue()).OfType<string>().ToList();
        List<string> sortedConstants = constants.Order().ToList();
        List<string> sortedCodes = Permissions.All.Order().ToList();
        Assert.Equal(sortedConstants, sortedCodes);
    }

    [Theory]
    [InlineData(Permissions.InvoicesView, "Invoices.View")]
    [InlineData(Permissions.InvoicesPrepare, "Invoices.Prepare")]
    [InlineData(Permissions.InvoicesStamp, "Invoices.Stamp")]
    [InlineData(Permissions.InvoicesCancel, "Invoices.Cancel")]
    public void FiscalCode_IsItsOwnPermission(string code, string expected)
    {
        Assert.Equal(expected, code);
        Assert.Contains(code, Permissions.All);
    }
}
