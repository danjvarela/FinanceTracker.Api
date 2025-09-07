using Domain.Entities;
using Domain.Enums;

namespace Application.Abstractions.Persistence;

public interface ITransactionRepository : IAsyncRepository<Transaction>
{
    Task<bool> TransactionExists(int id);

    Task<IReadOnlyList<Transaction>> GetFilteredTransactionsAsync(
        string? Search,
        int? CategoryId,
        int? AccountId,
        TransactionType? Type,
        DateTime? DateFrom,
        DateTime? DateTo,
        string? SortColumn,
        string? SortOrder
    );
}
