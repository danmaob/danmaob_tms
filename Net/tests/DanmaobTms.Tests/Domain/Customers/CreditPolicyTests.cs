using System;
using DanmaobTms.Domain.Customers;
using Xunit;

namespace DanmaobTms.Tests.Domain.Customers;

public sealed class CreditPolicyTests
{
    private static readonly Guid TenantId = Guid.Parse("3b4c5d6e-7f8a-4b9c-8d0e-2f3a4b5c6d7e");

    [Fact]
    public void Constructor_ValidDays_KeepsThem()
    {
        CreditPolicy policy = new CreditPolicy(TenantId, 45);
        Assert.Equal(TenantId, policy.TenantId);
        Assert.Equal(45, policy.DefaultCreditDays);
    }

    [Fact]
    public void Constructor_NegativeDays_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new CreditPolicy(TenantId, -1));
        Assert.Equal("defaultCreditDays", exception.ParamName);
        Assert.StartsWith("The credit days go from 0 to 365.", exception.Message);
    }

    [Fact]
    public void ChangeDefaultCreditDays_ValidDays_ChangesThem()
    {
        CreditPolicy policy = new CreditPolicy(TenantId, 30);
        policy.ChangeDefaultCreditDays(0);
        Assert.Equal(0, policy.DefaultCreditDays);
    }

    [Fact]
    public void ChangeDefaultCreditDays_TooManyDays_KeepsThePreviousDays()
    {
        CreditPolicy policy = new CreditPolicy(TenantId, 30);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => policy.ChangeDefaultCreditDays(366));
        Assert.Equal("defaultCreditDays", exception.ParamName);
        Assert.Equal(30, policy.DefaultCreditDays);
    }
}
