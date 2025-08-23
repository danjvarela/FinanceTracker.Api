using Domain.Enums;

namespace Application.Features.Transactions.Queries.GetTransactionsList;

public class TransactionsListVm
{
    public Guid Id { get; set; }

    public string Description { get; set; } = default!;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public CategoryDto Category { get; set; } = default!;
};
