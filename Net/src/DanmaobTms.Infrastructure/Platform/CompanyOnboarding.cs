using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Identity;
using DanmaobTms.Application.Platform;
using DanmaobTms.Domain.Auditing;
using DanmaobTms.Domain.Authorization;
using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Identity;
using DanmaobTms.Infrastructure.Identity;
using DanmaobTms.Infrastructure.Persistence;
using DanmaobTms.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Platform;

public sealed class CompanyOnboarding : ICompanyOnboarding
{
    public const int AccountNameMaxLength = 200;
    public const string NoAdministratorMessage = "A company onboarding requires a platform administrator.";
    private readonly TmsDbContext _context;
    private readonly DbContextOptions<TmsDbContext> _options;
    private readonly ICurrentUser _currentUser;
    private readonly IPasswordReset _passwordReset;
    private readonly TimeProvider _timeProvider;

    public CompanyOnboarding(TmsDbContext context, DbContextOptions<TmsDbContext> options, ICurrentUser currentUser, IPasswordReset passwordReset, TimeProvider timeProvider)
    {
        _context = context;
        _options = options;
        _currentUser = currentUser;
        _passwordReset = passwordReset;
        _timeProvider = timeProvider;
    }

    public async Task<CompanyOnboardingResult> CreateAsync(CompanyOnboardingInput input, string? ipAddress, CancellationToken cancellationToken)
    {
        CompanyOnboardingInput normalized = CompanyOnboardingRules.Normalize(input);
        CompanyOnboardingStatus? invalid = CompanyOnboardingRules.Validate(normalized);
        if (invalid is not null)
        {
            return new CompanyOnboardingResult(invalid.Value, Guid.Empty);
        }

        Guid? platformAdminId = _currentUser.UserId;
        if (platformAdminId is null)
        {
            throw new InvalidOperationException(NoAdministratorMessage);
        }

        if (await _context.Set<Tenant>().AnyAsync(candidate => candidate.IsActive && candidate.Rfc == normalized.Rfc, cancellationToken))
        {
            return new CompanyOnboardingResult(CompanyOnboardingStatus.RfcTaken, Guid.Empty);
        }

        if (await _context.Set<User>().AnyAsync(candidate => candidate.Email == normalized.AdministratorEmail, cancellationToken))
        {
            return new CompanyOnboardingResult(CompanyOnboardingStatus.EmailTaken, Guid.Empty);
        }

        string accountName = normalized.LegalName.Length > AccountNameMaxLength ? normalized.LegalName.Substring(0, AccountNameMaxLength) : normalized.LegalName;
        CustomerAccount account = new CustomerAccount(accountName);
        Tenant tenant = new Tenant(account.Id, normalized.Rfc, normalized.LegalName);
        User administrator = new User(account.Id, normalized.AdministratorEmail, normalized.AdministratorName);
        TenantMembership membership = new TenantMembership(tenant, administrator);
        using TmsDbContext companyContext = new TmsDbContext(_options, new ExplicitCurrentTenant(tenant.Id), new SystemCurrentUser(), _timeProvider);

        companyContext.Set<CustomerAccount>().Add(account);
        companyContext.Set<Tenant>().Add(tenant);
        companyContext.Set<User>().Add(administrator);
        companyContext.Set<TenantMembership>().Add(membership);
        AddRoles(companyContext, tenant, membership);
        AddMainBranch(companyContext, tenant, normalized);
        companyContext.Set<PlatformAuditEntry>().Add(new PlatformAuditEntry(platformAdminId.Value, nameof(Tenant), tenant.Id, AuditOperation.Created, null, Describe(normalized), _timeProvider.GetUtcNow()));
        await companyContext.SaveChangesAsync(cancellationToken);
        await _passwordReset.RequestAsync(normalized.AdministratorEmail, ipAddress, cancellationToken);
        return new CompanyOnboardingResult(CompanyOnboardingStatus.Succeeded, tenant.Id);
    }

    private static void AddRoles(TmsDbContext context, Tenant tenant, TenantMembership membership)
    {
        Role administratorRole = new Role(tenant.Id, RoleTemplates.AdministratorName, true);
        context.Set<Role>().Add(administratorRole);
        context.Set<MembershipRole>().Add(new MembershipRole(membership, administratorRole));
        foreach (RoleTemplate template in RoleTemplates.All)
        {
            Role role = new Role(tenant.Id, template.Name, false);
            context.Set<Role>().Add(role);
            foreach (string permission in template.PermissionCodes)
            {
                context.Set<RolePermission>().Add(new RolePermission(role, permission));
            }
        }
    }

    private static void AddMainBranch(TmsDbContext context, Tenant tenant, CompanyOnboardingInput input)
    {
        Branch branch = new Branch(tenant.Id, BranchRules.MainBranchName, true, input.PostalCode);
        context.Set<Branch>().Add(branch);
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.ServiceOrder, input.ServiceOrderSeries));
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.Trip, input.TripSeries));
        context.Set<DocumentSeries>().Add(new DocumentSeries(branch, DocumentType.Invoice, input.InvoiceSeries));
    }

    private static string Describe(CompanyOnboardingInput input)
    {
        Dictionary<string, string> values = new Dictionary<string, string>();
        values.Add("Rfc", input.Rfc);
        values.Add("LegalName", input.LegalName);
        values.Add("AdministratorEmail", input.AdministratorEmail);
        return JsonSerializer.Serialize(values);
    }
}
