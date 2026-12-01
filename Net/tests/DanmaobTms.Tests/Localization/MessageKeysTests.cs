using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Xunit;

namespace DanmaobTms.Tests.Localization;

public sealed class MessageKeysTests
{
    [Fact]
    public void EveryMessageKey_ExistsInDefaultDictionary()
    {
        string file = Path.Combine(AppContext.BaseDirectory, "Localization", "es.json");
        Dictionary<string, string> messages = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? new Dictionary<string, string>();
        Assembly[] assemblies = new Assembly[] { Assembly.Load("DanmaobTms.Domain"), Assembly.Load("DanmaobTms.Application"), Assembly.Load("DanmaobTms.Infrastructure"), Assembly.Load("DanmaobTms.Api") };

        List<string> keys = assemblies.SelectMany(assembly => assembly.GetTypes()).Where(type => type.Name.EndsWith("MessageKeys", StringComparison.Ordinal)).SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static)).Where(field => field.IsLiteral && field.FieldType == typeof(string)).Select(field => field.GetRawConstantValue()).OfType<string>().ToList();
        List<string> missing = keys.Where(key => !messages.ContainsKey(key)).ToList();

        Assert.NotEmpty(keys);
        Assert.Empty(missing);
    }
}
