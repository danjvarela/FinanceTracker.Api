using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class AccountConfiguration : EntityConfiguration<Account>
{
    public override void Configure(EntityTypeBuilder<Account> builder)
    {
        base.Configure(builder);

        builder.Property(a => a.Name)
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(t => t.Balance)
            .IsRequired()
            .HasConversion(
                v => (long)(v * 100),
                v => v / 100m
            );

        var createdDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Account
            {
                Id = 1,
                Name = "Cash",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 2,
                Name = "GCash EWallet",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 3,
                Name = "Paymaya EWallet",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 4,
                Name = "Gloan",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 5,
                Name = "Laiv's Loan",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 6,
                Name = "Maya Credit",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 7,
                Name = "Billease",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 8,
                Name = "Shopee Paylater",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 9,
                Name = "Tiktok Paylater",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 10,
                Name = "Seabank Savings",
                Balance = 0,
                CreatedAt = createdDate
            },
            new Account
            {
                Id = 11,
                Name = "Unionbank Savings",
                Balance = 0,
                CreatedAt = createdDate
            }
        );
    }
}
