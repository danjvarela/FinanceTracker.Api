using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class TransactionConfiguration : EntityConfiguration<Transaction>
{
    public override void Configure(EntityTypeBuilder<Transaction> builder)
    {
        base.Configure(builder);

        builder.Property(t => t.Description)
            .HasMaxLength(250);

        builder.Property(t => t.Date)
            .IsRequired();

        builder.Property(t => t.Amount)
            .IsRequired()
            .HasConversion(
                v => (long)(v * 100),
                v => v / 100m
            );

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>();

        builder.HasOne(t => t.Category)
            .WithMany()
            .HasForeignKey("CategoryId")
            .IsRequired();

        builder.HasOne(t => t.Account)
            .WithMany()
            .HasForeignKey("AccountId")
            .IsRequired();
    }
}
