using Domain.Entities;
using Domain.Enums;
using Domain.Responses;

namespace Application.Abstractions.Persistence;

public interface ITransactionRepository : IAsyncRepository<Transaction>
{
    Task<bool> TransactionExists(int id);

    Task<PaginatedResponse<Transaction>> GetFilteredTransactionsAsync(
        string? Search,
        int? CategoryId,
        int? AccountId,
        TransactionType? Type,
        DateTime? DateFrom,
        DateTime? DateTo,
        string? SortColumn,
        string? SortOrder,
        int? Page,
        int? PageSize
    );
}
