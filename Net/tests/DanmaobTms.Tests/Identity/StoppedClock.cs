using System;

namespace DanmaobTms.Tests.Identity;

public sealed class StoppedClock : TimeProvider
{
    private DateTimeOffset _utcNow;

    public StoppedClock(DateTimeOffset utcNow)
    {
        _utcNow = utcNow;
    }

    public override DateTimeOffset GetUtcNow()
    {
        return _utcNow;
    }

    public void Advance(TimeSpan duration)
    {
        _utcNow = _utcNow.Add(duration);
    }
}
