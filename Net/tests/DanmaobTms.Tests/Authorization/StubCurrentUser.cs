using System;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Tests.Authorization;

public sealed class StubCurrentUser : ICurrentUser

{
    public StubCurrentUser(Guid? userId)
    {
        UserId = userId;
    }

    public Guid? UserId { get; }
}
