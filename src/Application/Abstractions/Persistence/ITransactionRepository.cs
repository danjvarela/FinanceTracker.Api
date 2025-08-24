using Domain.Entities;

namespace Application.Abstractions.Persistence;

public interface ITransactionRepository : IAsyncRepository<Transaction>
{
    Task<bool> TransactionExists(Guid id);
}
