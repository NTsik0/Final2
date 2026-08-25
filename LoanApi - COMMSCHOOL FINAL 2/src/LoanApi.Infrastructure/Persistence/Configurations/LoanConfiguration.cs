namespace LoanApi.Infrastructure.Persistence.Configurations;

using LoanApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Amount).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(l => l.LoanType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(l => l.Currency).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(l => l.UserId);
        builder.HasIndex(l => l.Status);
    }
}
