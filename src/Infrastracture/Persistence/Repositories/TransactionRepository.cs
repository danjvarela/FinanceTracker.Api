using Application.Abstractions.Persistence;
using Domain.Entities;

namespace Persistence.Repositories;

public class TransactionRepository(FinanceTrackerApiDbContext dbContext) : BaseRepository<Transaction>(dbContext), ITransactionRepository
{

}
