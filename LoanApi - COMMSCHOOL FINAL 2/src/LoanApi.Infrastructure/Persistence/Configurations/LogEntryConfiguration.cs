namespace LoanApi.Infrastructure.Persistence.Configurations;

using LoanApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class LogEntryConfiguration : IEntityTypeConfiguration<LogEntry>
{
    public void Configure(EntityTypeBuilder<LogEntry> builder)
    {
        builder.ToTable("Logs");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Level).IsRequired().HasMaxLength(20);
        builder.Property(l => l.Message).IsRequired();
        builder.Property(l => l.Source).HasMaxLength(100);
    }
}
