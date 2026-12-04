using System;

namespace DanmaobTms.Application.Identity;

public interface ICurrentUser
{
    public Guid? UserId { get; }
}
