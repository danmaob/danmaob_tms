using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Application.Users;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Platform;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Users;

public sealed class UserManagement : IUserManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordReset _passwordReset;
    private readonly ISessionRenewal _sessionRenewal;

    public UserManagement(TmsDbContext context, ICurrentTenant currentTenant, ICurrentUser currentUser, IPasswordReset passwordReset, ISessionRenewal sessionRenewal)
    {
        _context = context;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
        _passwordReset = passwordReset;
        _sessionRenewal = sessionRenewal;
    }

    public async Task<IReadOnlyList<UserSummary>> ListAsync(CancellationToken cancellationToken)
    {
        List<TenantMembership> memberships = await _context.Set<TenantMembership>().AsNoTracking().ToListAsync(cancellationToken);
        List<Guid> userIds = memberships.Select(membership => membership.UserId).ToList();
        List<User> users = await _context.Set<User>().AsNoTracking().Where(user => userIds.Contains(user.Id)).OrderBy(user => user.DisplayName).ToListAsync(cancellationToken);
        List<MembershipRole> assignments = await _context.Set<MembershipRole>().AsNoTracking().ToListAsync(cancellationToken);
        return users.Select(user => UserRules.ToSummary(user, memberships.Single(membership => membership.UserId == user.Id), assignments)).ToList();
    }

    public async Task<UserCommandResult> CreateAsync(string email, string displayName, IReadOnlyList<Guid> roleIds, string? ipAddress, CancellationToken cancellationToken)
    {
        string normalizedEmail = email.Trim().ToLowerInvariant();
        string trimmedName = displayName.Trim();
        if (CompanyOnboardingRules.IsValidEmail(normalizedEmail) == false)
        {
            return new UserCommandResult(UserCommandStatus.InvalidEmail, null);
        }
        if (UserRules.IsValidDisplayName(trimmedName) == false)
        {
            return new UserCommandResult(UserCommandStatus.InvalidName, null);
        }
        List<Guid> distinctRoleIds = roleIds.Distinct().ToList();
        List<Role> roles = await _context.Set<Role>().Where(candidate => distinctRoleIds.Contains(candidate.Id)).ToListAsync(cancellationToken);
        if (roles.Count != distinctRoleIds.Count)
        {
            return new UserCommandResult(UserCommandStatus.UnknownRole, null);
        }
        if (await _context.Set<User>().AnyAsync(candidate => candidate.Email == normalizedEmail, cancellationToken))
        {
            return new UserCommandResult(UserCommandStatus.EmailTaken, null);
        }
        Guid tenantId = _currentTenant.TenantId;
        Tenant tenant = await _context.Set<Tenant>().SingleAsync(candidate => candidate.Id == tenantId, cancellationToken);
        User user = new User(tenant.CustomerAccountId, normalizedEmail, trimmedName);
        TenantMembership membership = new TenantMembership(tenant, user);
        List<MembershipRole> assignments = roles.Select(role => new MembershipRole(membership, role)).ToList();
        _context.Set<User>().Add(user);
        _context.Set<TenantMembership>().Add(membership);
        _context.Set<MembershipRole>().AddRange(assignments);
        await _context.SaveChangesAsync(cancellationToken);
        await _passwordReset.RequestAsync(normalizedEmail, ipAddress, cancellationToken);
        return new UserCommandResult(UserCommandStatus.Succeeded, UserRules.ToSummary(user, membership, assignments));
    }

    public async Task<UserCommandResult> UpdateAsync(Guid userId, string displayName, IReadOnlyList<Guid> roleIds, CancellationToken cancellationToken)
    {
        TenantMembership? found = await _context.Set<TenantMembership>().SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (found is null)
        {
            return new UserCommandResult(UserCommandStatus.NotFound, null);
        }
        TenantMembership membership = found;
        string trimmedName = displayName.Trim();
        if (UserRules.IsValidDisplayName(trimmedName) == false)
        {
            return new UserCommandResult(UserCommandStatus.InvalidName, null);
        }
        List<Guid> distinctRoleIds = roleIds.Distinct().ToList();
        List<Role> roles = await _context.Set<Role>().Where(candidate => distinctRoleIds.Contains(candidate.Id)).ToListAsync(cancellationToken);
        if (roles.Count != distinctRoleIds.Count)
        {
            return new UserCommandResult(UserCommandStatus.UnknownRole, null);
        }
        bool keepsAdministrator = roles.Any(role => role.IsSystem);
        if (keepsAdministrator == false && await UserRules.IsLastActiveAdministratorAsync(_context, membership, cancellationToken))
        {
            return new UserCommandResult(UserCommandStatus.LastAdministrator, null);
        }
        Guid membershipId = membership.Id;
        User user = await _context.Set<User>().SingleAsync(candidate => candidate.Id == userId, cancellationToken);
        List<MembershipRole> current = await _context.Set<MembershipRole>().Where(candidate => candidate.MembershipId == membershipId).ToListAsync(cancellationToken);
        List<MembershipRole> removed = current.Where(assignment => distinctRoleIds.Contains(assignment.RoleId) == false).ToList();
        List<MembershipRole> added = roles.Where(role => current.All(assignment => assignment.RoleId != role.Id)).Select(role => new MembershipRole(membership, role)).ToList();
        user.Rename(trimmedName);
        _context.Set<MembershipRole>().RemoveRange(removed);
        _context.Set<MembershipRole>().AddRange(added);
        await _context.SaveChangesAsync(cancellationToken);
        List<MembershipRole> kept = current.Except(removed).Concat(added).ToList();
        return new UserCommandResult(UserCommandStatus.Succeeded, UserRules.ToSummary(user, membership, kept));
    }

    public async Task<UserCommandStatus> DeactivateAsync(Guid userId, CancellationToken cancellationToken)
    {
        TenantMembership? membership = await _context.Set<TenantMembership>().SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (membership is null)
        {
            return UserCommandStatus.NotFound;
        }
        if (_currentUser.UserId == userId)
        {
            return UserCommandStatus.SelfDeactivation;
        }
        if (await UserRules.IsLastActiveAdministratorAsync(_context, membership, cancellationToken))
        {
            return UserCommandStatus.LastAdministrator;
        }
        membership.Deactivate();
        await _context.SaveChangesAsync(cancellationToken);
        await _sessionRenewal.RevokeUserSessionsAsync(userId, cancellationToken);
        return UserCommandStatus.Succeeded;
    }

    public async Task<UserCommandStatus> ReactivateAsync(Guid userId, CancellationToken cancellationToken)
    {
        TenantMembership? membership = await _context.Set<TenantMembership>().SingleOrDefaultAsync(candidate => candidate.UserId == userId, cancellationToken);
        if (membership is null)
        {
            return UserCommandStatus.NotFound;
        }
        membership.Activate();
        await _context.SaveChangesAsync(cancellationToken);
        return UserCommandStatus.Succeeded;
    }
}
