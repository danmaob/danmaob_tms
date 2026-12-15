using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Users;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Users;

public static class UserRules
{
    public const int DisplayNameMaxLength = 200;

    public static bool IsValidDisplayName(string displayName)
    {
        return displayName.Length > 0 && displayName.Length <= DisplayNameMaxLength;
    }

    public static async Task<bool> IsLastActiveAdministratorAsync(TmsDbContext context, TenantMembership membership, CancellationToken cancellationToken)
    {
        if (membership.IsActive == false)
        {
            return false;
        }

        Role? administratorRole = await context.Set<Role>().SingleOrDefaultAsync(candidate => candidate.IsSystem, cancellationToken);

        if (administratorRole is null)
        {
            return false;
        }

        Guid administratorRoleId = administratorRole.Id;

        List<Guid> administratorMembershipIds = await context.Set<MembershipRole>().Where(candidate => candidate.RoleId == administratorRoleId).Select(candidate => candidate.MembershipId).ToListAsync(cancellationToken);

        if (administratorMembershipIds.Contains(membership.Id) == false)
        {
            return false;
        }

        int activeAdministrators = await context.Set<TenantMembership>().CountAsync(candidate => candidate.IsActive && administratorMembershipIds.Contains(candidate.Id), cancellationToken);

        return activeAdministrators == 1;
    }

    public static UserSummary ToSummary(User user, TenantMembership membership, IReadOnlyList<MembershipRole> assignments)
    {
        List<Guid> roleIds = assignments.Where(assignment => assignment.MembershipId == membership.Id).Select(assignment => assignment.RoleId).Order().ToList();

        return new UserSummary(user.Id, user.Email, user.DisplayName, membership.IsActive, roleIds);
    }
}
