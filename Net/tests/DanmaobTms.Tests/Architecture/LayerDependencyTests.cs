using System.Reflection;
using NetArchTest.Rules;
using Xunit;

namespace DanmaobTms.Tests.Architecture;

public sealed class LayerDependencyTests
{
    private static readonly Assembly DomainAssembly = Assembly.Load("DanmaobTms.Domain");
    private static readonly Assembly ApplicationAssembly = Assembly.Load("DanmaobTms.Application");
    private static readonly Assembly InfrastructureAssembly = Assembly.Load("DanmaobTms.Infrastructure");
    private static readonly Assembly ApiAssembly = Assembly.Load("DanmaobTms.Api");

    [Fact]
    public void Domain_DoesNotDependOnOtherLayers()
    {
        TestResult result = Types.InAssembly(DomainAssembly).ShouldNot().HaveDependencyOnAny("DanmaobTms.Application", "DanmaobTms.Infrastructure", "DanmaobTms.Api").GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_DoesNotDependOnInfrastructureOrApi()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly).ShouldNot().HaveDependencyOnAny("DanmaobTms.Infrastructure", "DanmaobTms.Api").GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Infrastructure_DoesNotDependOnApi()
    {
        TestResult result = Types.InAssembly(InfrastructureAssembly).ShouldNot().HaveDependencyOn("DanmaobTms.Api").GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Domain_DoesNotDependOnFrameworksOrDanmaobCfdi()
    {
        TestResult result = Types.InAssembly(DomainAssembly).ShouldNot().HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "DanmaobCfdi").GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_DoesNotDependOnFrameworksOrDanmaobCfdi()
    {
        TestResult result = Types.InAssembly(ApplicationAssembly).ShouldNot().HaveDependencyOnAny("Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore", "DanmaobCfdi").GetResult();
        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Solution_DoesNotUseMediatR()
    {
        TestResult result = Types.InAssemblies(new[] { DomainAssembly, ApplicationAssembly, InfrastructureAssembly, ApiAssembly }).ShouldNot().HaveDependencyOn("MediatR").GetResult();
        Assert.True(result.IsSuccessful);
    }
}
