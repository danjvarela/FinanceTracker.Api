using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Repositories;

public class TransactionRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Transaction>(dbContext), ITransactionRepository
{
    private readonly FinanceTrackerApiDbContext _dbContext = dbContext;
    public async Task<bool> TransactionExists(Guid id)
    {
        return await _dbContext.Transactions.AnyAsync(t => t.Id == id);
    }
}
