using System;

namespace DanmaobTms.Domain.Common;

public interface IAudited
{
    public Guid Id { get; }
}
