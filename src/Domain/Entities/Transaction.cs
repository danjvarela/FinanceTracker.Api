using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public sealed class Transaction(Guid id) : Entity(id)
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public Category Category { get; set; } = default!;

    public Account Account { get; set; } = default!;
}
