using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DanmaobTms.Application.Customers;
using DanmaobTms.Domain.Customers;
using DanmaobTms.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DanmaobTms.Infrastructure.Customers;

public static class CustomerQueries
{
    public static async Task<bool> ExistsAsync(TmsDbContext context, Guid customerId, CancellationToken cancellationToken)
    {
        return await context.Set<Customer>().AnyAsync(candidate => candidate.Id == customerId, cancellationToken);
    }

    public static async Task<bool> IsRfcTakenAsync(TmsDbContext context, string rfc, Guid exceptCustomerId, CancellationToken cancellationToken)
    {
        if (CustomerRules.IsGenericRfc(rfc))
        {
            return false;
        }

        return await context.Set<Customer>().AnyAsync(candidate => candidate.IsActive && candidate.Rfc == rfc && candidate.Id != exceptCustomerId, cancellationToken);
    }

    public static async Task<int> FindDefaultCreditDaysAsync(TmsDbContext context, CancellationToken cancellationToken)
    {
        CreditPolicy? policy = await context.Set<CreditPolicy>().AsNoTracking().SingleOrDefaultAsync(cancellationToken);

        return policy?.DefaultCreditDays ?? CustomerRules.DefaultCreditDays;
    }

    public static IQueryable<Customer> Search(IQueryable<Customer> query, string text)
    {
        return query.Where(candidate => candidate.LegalName.Contains(text) || candidate.Rfc.Contains(text.ToUpperInvariant()));
    }

    public static CustomerSummary ToSummary(Customer customer)
    {
        return new CustomerSummary(customer.Id, customer.Rfc, customer.LegalName, customer.TaxRegime, customer.FiscalPostalCode, customer.CfdiUse, customer.TaxResidence, customer.ForeignTaxId, customer.CreditDays, customer.IsActive);
    }

    public static ContactSummary ToContact(CustomerContact contact)
    {
        return new ContactSummary(contact.Id, contact.Name, contact.Email, contact.Phone, contact.IsBilling);
    }

    public static AddressSummary ToAddress(CustomerAddress address)
    {
        return new AddressSummary(address.Id, address.Name, address.PostalCode, address.Street, address.ExteriorNumber, address.InteriorNumber, address.Neighborhood, address.Municipality, address.State);
    }
}
