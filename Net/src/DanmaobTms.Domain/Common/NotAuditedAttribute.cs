using System;

namespace DanmaobTms.Domain.Common;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
public sealed class NotAuditedAttribute : Attribute
{
}
