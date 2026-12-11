using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Roles;
using DanmaobTms.Application.Tenancy;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Roles;

public sealed class RoleManagement : IRoleManagement
{
    private readonly TmsDbContext _context;
    private readonly ICurrentTenant _currentTenant;

    public RoleManagement(TmsDbContext context, ICurrentTenant currentTenant)
    {
        _context = context;
        _currentTenant = currentTenant;
    }

    public async Task<IReadOnlyList<RoleSummary>> ListAsync(CancellationToken cancellationToken)
    {
        List<Role> roles = await _context.Set<Role>().AsNoTracking().OrderByDescending(candidate => candidate.IsSystem).ThenBy(candidate => candidate.Name).ToListAsync(cancellationToken);
        List<RolePermission> rolePermissions = await _context.Set<RolePermission>().AsNoTracking().ToListAsync(cancellationToken);
        return roles.Select(candidate => RoleRules.ToSummary(candidate, rolePermissions)).ToList();
    }

    public async Task<RoleCommandResult> CreateAsync(string name, IReadOnlyList<string> permissions, CancellationToken cancellationToken)
    {
        string trimmedName = name.Trim();
        if (RoleRules.IsValidName(trimmedName) == false)
        {
            return new RoleCommandResult(RoleCommandStatus.InvalidName, null);
        }
        if (RoleRules.AreCatalogCodes(permissions) == false)
        {
            return new RoleCommandResult(RoleCommandStatus.UnknownPermission, null);
        }
        bool nameTaken = await _context.Set<Role>().AnyAsync(candidate => candidate.Name == trimmedName, cancellationToken);
        if (nameTaken)
        {
            return new RoleCommandResult(RoleCommandStatus.NameTaken, null);
        }
        Role role = new Role(_currentTenant.TenantId, trimmedName, false);
        List<RolePermission> rolePermissions = permissions.Distinct().Select(code => new RolePermission(role, code)).ToList();
        _context.Set<Role>().Add(role);
        _context.Set<RolePermission>().AddRange(rolePermissions);
        await _context.SaveChangesAsync(cancellationToken);
        return new RoleCommandResult(RoleCommandStatus.Succeeded, RoleRules.ToSummary(role, rolePermissions));
    }

    public async Task<RoleCommandResult> UpdateAsync(Guid roleId, string name, IReadOnlyList<string> permissions, CancellationToken cancellationToken)
    {
        Role? found = await _context.Set<Role>().SingleOrDefaultAsync(candidate => candidate.Id == roleId, cancellationToken);
        if (found is null)
        {
            return new RoleCommandResult(RoleCommandStatus.NotFound, null);
        }
        if (found.IsSystem)
        {
            return new RoleCommandResult(RoleCommandStatus.SystemRole, null);
        }
        string trimmedName = name.Trim();
        if (RoleRules.IsValidName(trimmedName) == false)
        {
            return new RoleCommandResult(RoleCommandStatus.InvalidName, null);
        }
        if (RoleRules.AreCatalogCodes(permissions) == false)
        {
            return new RoleCommandResult(RoleCommandStatus.UnknownPermission, null);
        }
        bool nameTaken = await _context.Set<Role>().AnyAsync(candidate => candidate.Id != roleId && candidate.Name == trimmedName, cancellationToken);
        if (nameTaken)
        {
            return new RoleCommandResult(RoleCommandStatus.NameTaken, null);
        }
        Role role = found;
        List<string> codes = permissions.Distinct().ToList();
        List<RolePermission> current = await _context.Set<RolePermission>().Where(candidate => candidate.RoleId == roleId).ToListAsync(cancellationToken);
        List<RolePermission> removed = current.Where(rolePermission => codes.Contains(rolePermission.Permission) == false).ToList();
        List<RolePermission> added = codes.Where(code => current.All(rolePermission => rolePermission.Permission != code)).Select(code => new RolePermission(role, code)).ToList();
        role.Rename(trimmedName);
        _context.Set<RolePermission>().RemoveRange(removed);
        _context.Set<RolePermission>().AddRange(added);
        await _context.SaveChangesAsync(cancellationToken);
        List<RolePermission> kept = current.Except(removed).Concat(added).ToList();
        return new RoleCommandResult(RoleCommandStatus.Succeeded, RoleRules.ToSummary(role, kept));
    }

    public async Task<RoleCommandStatus> DeleteAsync(Guid roleId, CancellationToken cancellationToken)
    {
        Role? role = await _context.Set<Role>().SingleOrDefaultAsync(candidate => candidate.Id == roleId, cancellationToken);
        if (role is null)
        {
            return RoleCommandStatus.NotFound;
        }
        if (role.IsSystem)
        {
            return RoleCommandStatus.SystemRole;
        }
        bool inUse = await _context.Set<MembershipRole>().AnyAsync(candidate => candidate.RoleId == roleId, cancellationToken);
        if (inUse)
        {
            return RoleCommandStatus.InUse;
        }
        List<RolePermission> rolePermissions = await _context.Set<RolePermission>().Where(candidate => candidate.RoleId == roleId).ToListAsync(cancellationToken);
        _context.Set<RolePermission>().RemoveRange(rolePermissions);
        _context.Set<Role>().Remove(role);
        await _context.SaveChangesAsync(cancellationToken);
        return RoleCommandStatus.Succeeded;
    }
}
