using System;
using System.Linq;
using DanmaobTms.Domain.Companies;
using Xunit;

namespace DanmaobTms.Tests.Domain.Companies;

public sealed class CompanyTimeZonesTests
{
    [Fact]
    public void Default_IsMexicoCityAndTheFirstZone()
    {
        Assert.Equal("America/Mexico_City", CompanyTimeZones.Default);
        Assert.Equal(CompanyTimeZones.Default, CompanyTimeZones.All[0]);
    }

    [Fact]
    public void All_HasThirteenDistinctZones()
    {
        int distinctCount = CompanyTimeZones.All.Distinct().Count();
        Assert.Equal(13, CompanyTimeZones.All.Count);
        Assert.Equal(13, distinctCount);
    }

    [Fact]
    public void All_EveryZoneIsKnownByTheSystem()
    {
        Assert.All(CompanyTimeZones.All, zone => Assert.Equal(zone, TimeZoneInfo.FindSystemTimeZoneById(zone).Id));
    }
}
