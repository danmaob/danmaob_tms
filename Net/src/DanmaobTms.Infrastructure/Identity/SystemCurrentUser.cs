using System;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Infrastructure.Identity;

public sealed class SystemCurrentUser : ICurrentUser
{
    public Guid? UserId => null;
}
