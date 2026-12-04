using System;

namespace DanmaobTms.Application.Identity;

public interface IAccessTokenIssuer
{
    public IssuedAccessToken Issue(Guid userId, Guid customerAccountId, Guid tenantId);
}
