using System;
using DanmaobTms.Domain.Common;
using DanmaobTms.Domain.Documents;
using Xunit;

namespace DanmaobTms.Tests.Domain.Documents;

public sealed class ExpiryPolicyTests
{
    private static readonly Guid TenantId = Guid.Parse("9e0f1a2b-3c4d-4e5f-8a6b-7c8d9e0f1a2b");

    [Fact]
    public void Constructor_ValidData_KeepsTheSettings()
    {
        ExpiryPolicy policy = new ExpiryPolicy(TenantId, ExpiringDocumentType.SctPermit, 60, 15, DispatchRule.Warn);
        Assert.Equal(TenantId, policy.TenantId);
        Assert.Equal(ExpiringDocumentType.SctPermit, policy.DocumentType);
        Assert.Equal(60, policy.ExpiringSoonDays);
        Assert.Equal(15, policy.UrgentDays);
        Assert.Equal(DispatchRule.Warn, policy.DispatchRule);
        Assert.IsAssignableFrom<IAudited>(policy);
    }

    [Fact]
    public void Constructor_UrgentAfterExpiringSoon_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiryPolicy(TenantId, ExpiringDocumentType.SctPermit, 7, 30, DispatchRule.Block));
        Assert.Equal("expiringSoonDays", exception.ParamName);
        Assert.StartsWith("The urgent days go from 0 to the expiring soon days, and these up to 365.", exception.Message);
    }

    [Fact]
    public void Constructor_UndefinedDispatchRule_Throws()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new ExpiryPolicy(TenantId, ExpiringDocumentType.SctPermit, 30, 7, (DispatchRule)99));
        Assert.Equal("dispatchRule", exception.ParamName);
        Assert.StartsWith("The dispatch rule is not supported.", exception.Message);
    }

    [Fact]
    public void Update_ValidData_ChangesTheSettings()
    {
        ExpiryPolicy policy = new ExpiryPolicy(TenantId, ExpiringDocumentType.SctPermit, 30, 7, DispatchRule.Block);
        policy.Update(45, 10, DispatchRule.Warn);
        Assert.Equal(45, policy.ExpiringSoonDays);
        Assert.Equal(10, policy.UrgentDays);
        Assert.Equal(DispatchRule.Warn, policy.DispatchRule);
    }

    [Fact]
    public void Update_InvalidThresholds_ThrowsAndKeepsTheSettings()
    {
        ExpiryPolicy policy = new ExpiryPolicy(TenantId, ExpiringDocumentType.SctPermit, 30, 7, DispatchRule.Block);
        ArgumentException exception = Assert.Throws<ArgumentException>(() => policy.Update(400, 7, DispatchRule.Warn));
        Assert.Equal("expiringSoonDays", exception.ParamName);
        Assert.Equal(30, policy.ExpiringSoonDays);
        Assert.Equal(DispatchRule.Block, policy.DispatchRule);
    }
}
