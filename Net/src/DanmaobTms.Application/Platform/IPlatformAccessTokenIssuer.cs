using System;
using DanmaobTms.Application.Identity;

namespace DanmaobTms.Application.Platform;

public interface IPlatformAccessTokenIssuer
{
    public IssuedAccessToken Issue(Guid platformAdminId);
}
