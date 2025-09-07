using System.Linq.Expressions;
using Application.Abstractions.Persistence;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class TransactionRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Transaction>(dbContext), ITransactionRepository
{
    private readonly FinanceTrackerApiDbContext _dbContext = dbContext;
    public async Task<bool> TransactionExists(int id)
    {
        return await _dbContext.Transactions.AnyAsync(t => t.Id == id);
    }

    public async Task<IReadOnlyList<Transaction>> GetFilteredTransactionsAsync(
        string? Search,
        int? CategoryId,
        int? AccountId,
        TransactionType? Type,
        DateTime? DateFrom,
        DateTime? DateTo,
        string? SortColumn,
        string? SortOrder
    )
    {
        var collection = _dbContext.Transactions as IQueryable<Transaction>;

        if (!string.IsNullOrWhiteSpace(Search))
        {
            collection = collection.Where(
                t => !string.IsNullOrEmpty(t.Description) && t.Description.ToLower().Contains(Search.ToLower())
            );
        }

        if (CategoryId != null)
        {
            collection = collection.Where(t => t.CategoryId == CategoryId);
        }

        if (AccountId != null)
        {
            collection = collection.Where(t => t.AccountId == AccountId);
        }

        if (Type != null)
        {
            collection = collection.Where(t => t.Type == Type);
        }

        if (DateFrom != null)
        {
            collection = collection.Where(t => t.Date >= DateFrom);
        }

        if (DateTo != null)
        {
            collection = collection.Where(t => t.Date <= DateTo);
        }

        Expression<Func<Transaction, object>> columnSelector = SortColumn?.ToLower() switch
        {
            "description" => transaction => transaction.Description,
            "date" => transaction => transaction.Date,
            _ => transaction => transaction.Date,
        };

        if (SortOrder == "desc")
        {
            collection = collection.OrderByDescending(columnSelector);
        }
        else
        {
            collection = collection.OrderBy(columnSelector);
        }

        return await collection.ToListAsync();
    }
}
