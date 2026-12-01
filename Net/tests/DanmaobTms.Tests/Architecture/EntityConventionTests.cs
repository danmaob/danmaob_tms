using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DanmaobTms.Domain.Common;
using Xunit;

namespace DanmaobTms.Tests.Architecture;

public sealed class EntityConventionTests
{
    [Fact]
    public void DomainEntities_FollowTheEntityConventions()
    {
        List<Type> entityTypes = typeof(Entity).Assembly.GetTypes()
            .Where(type => typeof(Entity).IsAssignableFrom(type))
            .ToList();

        List<string> violations = [];

        foreach (Type type in entityTypes)
        {
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static))
            {
                MethodInfo? setter = property.SetMethod;
                if (setter is not null && setter.IsPublic)
                {
                    violations.Add($"{type.FullName} has a public setter on {property.Name}");
                }
            }

            foreach (MethodInfo method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (method.Name == "Create")
                {
                    violations.Add($"{type.FullName} has a static Create method");
                }
            }

            ConstructorInfo? constructor = type.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, Type.EmptyTypes);
            if (constructor is null || constructor.IsFamily == false)
            {
                violations.Add($"{type.FullName} has no protected parameterless constructor");
            }
        }

        Assert.Contains(typeof(TenantOwnedEntity), entityTypes);

        Assert.Empty(violations);
    }
}
