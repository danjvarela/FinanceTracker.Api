using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Domain.Enums;

namespace Persistence.Seeders;

public class DevelopmentSeeder(FinanceTrackerApiDbContext context, ILogger<DevelopmentSeeder> logger)
{
    private readonly FinanceTrackerApiDbContext _context = context;
    private readonly ILogger<DevelopmentSeeder> _logger = logger;

    public async Task SeedAsync()
    {
        try
        {
            await ResetDatabaseAsync();
            await _context.Database.MigrateAsync();
            if (!await _context.Transactions.AnyAsync())
            {
                await SeedTransactionsAsync();
                _logger.LogInformation("Successfully seeded transactions");
            }

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured while seeding the database");
            throw;
        }
    }

    private async Task ResetDatabaseAsync()
    {
        _logger.LogInformation("Resetting transactions...");
        await _context.Transactions.ExecuteDeleteAsync();
        _logger.LogInformation("Reset transactions complete");
    }

    private async Task SeedTransactionsAsync()
    {
        var transactions = new List<Transaction>
        {
            new() {
                Id = 1,
                Description = "Monthly Salary",
                Amount = 45000.00m,
                Date = DateTime.UtcNow.AddDays(-25),
                Type = TransactionType.Income,
                CategoryId = 15, // Salary
                AccountId = 2,   // GCash EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new() {
                Id = 2,
                Description = "Grocery Shopping at SM",
                Amount = 2500.50m,
                Date = DateTime.UtcNow.AddDays(-20),
                Type = TransactionType.Expense,
                CategoryId = 4,  // Food
                AccountId = 1,   // Cash
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new() {
                Id = 3,
                Description = "Monthly Rent Payment",
                Amount = 15000.00m,
                Date = DateTime.UtcNow.AddDays(-18),
                Type = TransactionType.Expense,
                CategoryId = 11, // Rent
                AccountId = 11,  // Unionbank Savings
                CreatedAt = DateTime.UtcNow.AddDays(-18),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-18)
            },
            new()
            {
                Id = 4,
                Description = "Shopee Cashback",
                Amount = 150.00m,
                Date = DateTime.UtcNow.AddDays(-15),
                Type = TransactionType.Income,
                CategoryId = 16, // Cashbacks
                AccountId = 8,   // Shopee Paylater
                CreatedAt = DateTime.UtcNow.AddDays(-15),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new()
            {
                Id = 5,
                Description = "Jeepney Fare to Office",
                Amount = 25.00m,
                Date = DateTime.UtcNow.AddDays(-14),
                Type = TransactionType.Expense,
                CategoryId = 14, // Transport
                AccountId = 1,   // Cash
                CreatedAt = DateTime.UtcNow.AddDays(-14),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-14)
            },
            new()
            {
                Id = 6,
                Description = "Netflix Subscription",
                Amount = 549.00m,
                Date = DateTime.UtcNow.AddDays(-12),
                Type = TransactionType.Expense,
                CategoryId = 13, // Subscriptions
                AccountId = 3,   // Paymaya EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-12),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-12)
            },
            new()
            {
                Id = 7,
                Description = "Mother's Medicine",
                Amount = 850.00m,
                Date = DateTime.UtcNow.AddDays(-10),
                Type = TransactionType.Expense,
                CategoryId = 6,  // Health
                AccountId = 2,   // GCash EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new()
            {
                Id = 8,
                Description = "Programming Books",
                Amount = 1200.00m,
                Date = DateTime.UtcNow.AddDays(-8),
                Type = TransactionType.Expense,
                CategoryId = 1,  // Books
                AccountId = 10,  // Seabank Savings
                CreatedAt = DateTime.UtcNow.AddDays(-8),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-8)
            },
            new()
            {
                Id = 9,
                Description = "Transfer from Savings",
                Amount = 5000.00m,
                Date = DateTime.UtcNow.AddDays(-7),
                Type = TransactionType.Income,
                CategoryId = 18, // Transfer
                AccountId = 2,   // GCash EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-7)
            },
            new()
            {
                Id = 10,
                Description = "Dog Food and Vitamins",
                Amount = 750.00m,
                Date = DateTime.UtcNow.AddDays(-6),
                Type = TransactionType.Expense,
                CategoryId = 10, // Pets
                AccountId = 1,   // Cash
                CreatedAt = DateTime.UtcNow.AddDays(-6),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-6)
            },
            new()
            {
                Id = 11,
                Description = "Laundromat",
                Amount = 120.00m,
                Date = DateTime.UtcNow.AddDays(-5),
                Type = TransactionType.Expense,
                CategoryId = 8,  // Laundry
                AccountId = 1,   // Cash
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-5)
            },
            new()
            {
                Id = 12,
                Description = "Birthday Gift for Friend",
                Amount = 800.00m,
                Date = DateTime.UtcNow.AddDays(-4),
                Type = TransactionType.Expense,
                CategoryId = 5,  // Gift
                AccountId = 3,   // Paymaya EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-4)
            },
            new()
            {
                Id = 13,
                Description = "Coffee with Colleagues",
                Amount = 350.00m,
                Date = DateTime.UtcNow.AddDays(-3),
                Type = TransactionType.Expense,
                CategoryId = 12, // Social Life
                AccountId = 2,   // GCash EWallet
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                Id = 14,
                Description = "Bank Fee Refund",
                Amount = 100.00m,
                Date = DateTime.UtcNow.AddDays(-2),
                Type = TransactionType.Income,
                CategoryId = 17, // Audit Adjustment
                AccountId = 11,  // Unionbank Savings
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-2)
            },
            new()
            {
                Id = 15,
                Description = "Household Cleaning Supplies",
                Amount = 450.00m,
                Date = DateTime.UtcNow.AddDays(-1),
                Type = TransactionType.Expense,
                CategoryId = 7,  // Household
                AccountId = 1,   // Cash
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                LastUpdatedAt = DateTime.UtcNow.AddDays(-1)
            }
        };

        await _context.Transactions.AddRangeAsync(transactions);
        await _context.SaveChangesAsync();
    }
}
