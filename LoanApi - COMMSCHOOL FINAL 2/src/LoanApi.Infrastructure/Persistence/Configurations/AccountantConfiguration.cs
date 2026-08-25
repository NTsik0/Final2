namespace LoanApi.Infrastructure.Persistence.Configurations;

using LoanApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AccountantConfiguration : IEntityTypeConfiguration<Accountant>
{
    public void Configure(EntityTypeBuilder<Accountant> builder)
    {
        builder.ToTable("Accountants");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FirstName).IsRequired().HasMaxLength(50);
        builder.Property(a => a.LastName).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Username).IsRequired().HasMaxLength(30);
        builder.Property(a => a.PasswordHash).IsRequired();

        builder.HasIndex(a => a.Username).IsUnique();
    }
}
