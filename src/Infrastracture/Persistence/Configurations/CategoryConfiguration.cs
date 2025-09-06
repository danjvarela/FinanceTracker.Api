using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class CategoryConfiguration : EntityConfiguration<Category>
{
    public override void Configure(EntityTypeBuilder<Category> builder)
    {
        base.Configure(builder);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(t => t.Type)
            .IsRequired()
            .HasConversion<string>();

        var createdDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Category
            {
                Id = 1,
                Type = TransactionType.Expense,
                Name = "Books",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 2,
                Type = TransactionType.Expense,
                Name = "Family Support",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 3,
                Type = TransactionType.Expense,
                Name = "Fees",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 4,
                Type = TransactionType.Expense,
                Name = "Food",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 5,
                Type = TransactionType.Expense,
                Name = "Gift",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 6,
                Type = TransactionType.Expense,
                Name = "Health",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 7,
                Type = TransactionType.Expense,
                Name = "Household",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 8,
                Type = TransactionType.Expense,
                Name = "Laundry",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 9,
                Type = TransactionType.Expense,
                Name = "Others",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 10,
                Type = TransactionType.Expense,
                Name = "Pets",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 11,
                Type = TransactionType.Expense,
                Name = "Rent",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 12,
                Type = TransactionType.Expense,
                Name = "Social Life",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 13,
                Type = TransactionType.Expense,
                Name = "Subscriptions",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 14,
                Type = TransactionType.Expense,
                Name = "Transport",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 15,
                Type = TransactionType.Income,
                Name = "Salary",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 16,
                Type = TransactionType.Income,
                Name = "Cashbacks",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 17,
                Type = TransactionType.Income,
                Name = "Audit Adjustment",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 18,
                Type = TransactionType.Income,
                Name = "Transfer",
                CreatedAt = createdDate
            },
            new Category
            {
                Id = 19,
                Type = TransactionType.Income,
                Name = "Others",
                CreatedAt = createdDate
            }
        );
    }
}
