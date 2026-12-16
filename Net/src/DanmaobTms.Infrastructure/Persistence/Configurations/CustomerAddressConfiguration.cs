using DanmaobTms.Domain.Branches;
using DanmaobTms.Domain.Companies;
using DanmaobTms.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses");
        builder.HasKey(address => address.Id);
        builder.Property(address => address.Id).ValueGeneratedNever();
        builder.Property(address => address.TenantId).IsRequired();
        builder.Property(address => address.CustomerId).IsRequired();
        builder.Property(address => address.Name).IsRequired().HasMaxLength(CustomerRules.AddressNameMaxLength);
        builder.Property(address => address.PostalCode).IsRequired().HasMaxLength(CompanyRules.PostalCodeLength);
        builder.Property(address => address.Street).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(address => address.ExteriorNumber).HasMaxLength(BranchRules.NumberMaxLength);
        builder.Property(address => address.InteriorNumber).HasMaxLength(BranchRules.NumberMaxLength);
        builder.Property(address => address.Neighborhood).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(address => address.Municipality).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(address => address.State).HasMaxLength(BranchRules.AddressMaxLength);
        builder.Property(address => address.IsActive).IsRequired();
        builder.HasOne<Customer>().WithMany().HasForeignKey(address => new { address.CustomerId, address.TenantId }).HasPrincipalKey(customer => new { customer.Id, customer.TenantId }).OnDelete(DeleteBehavior.Restrict);
    }
}
