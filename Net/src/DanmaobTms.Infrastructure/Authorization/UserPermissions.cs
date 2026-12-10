using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Authorization;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Authorization;

public sealed class UserPermissions : IUserPermissions
{
    private readonly TmsDbContext _context;

    public UserPermissions(TmsDbContext context)
    {
        _context = context;
    }

    public async Task<bool> HasPermissionAsync(Guid userId, string permission, CancellationToken cancellationToken)
    {
        TenantMembership? membership = await _context.Set<TenantMembership>().AsNoTracking().SingleOrDefaultAsync(candidate => candidate.UserId == userId && candidate.IsActive, cancellationToken);
        if (membership is null)
        {
            return false;
        }
        Guid membershipId = membership.Id;
        List<Guid> roleIds = await _context.Set<MembershipRole>().AsNoTracking().Where(assignment => assignment.MembershipId == membershipId).Select(assignment => assignment.RoleId).ToListAsync(cancellationToken);
        bool hasSystemRole = await _context.Set<Role>().AnyAsync(role => roleIds.Contains(role.Id) && role.IsSystem, cancellationToken);
        if (hasSystemRole)
        {
            return true;
        }
        return await _context.Set<RolePermission>().AnyAsync(rolePermission => roleIds.Contains(rolePermission.RoleId) && rolePermission.Permission == permission, cancellationToken);
    }
}
