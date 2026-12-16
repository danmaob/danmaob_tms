using DanmaobTms.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DanmaobTms.Infrastructure.Persistence.Configurations;

public sealed class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
{
    public void Configure(EntityTypeBuilder<CustomerContact> builder)
    {
        builder.ToTable("CustomerContacts");
        builder.HasKey(contact => contact.Id);
        builder.Property(contact => contact.Id).ValueGeneratedNever();
        builder.Property(contact => contact.TenantId).IsRequired();
        builder.Property(contact => contact.CustomerId).IsRequired();
        builder.Property(contact => contact.Name).IsRequired().HasMaxLength(ContactRules.NameMaxLength);
        builder.Property(contact => contact.Email).HasMaxLength(ContactRules.EmailMaxLength);
        builder.Property(contact => contact.Phone).HasMaxLength(ContactRules.PhoneMaxLength);
        builder.Property(contact => contact.IsBilling).IsRequired();
        builder.HasOne<Customer>().WithMany().HasForeignKey(contact => new { contact.CustomerId, contact.TenantId }).HasPrincipalKey(customer => new { customer.Id, customer.TenantId }).OnDelete(DeleteBehavior.Restrict);
    }
}
