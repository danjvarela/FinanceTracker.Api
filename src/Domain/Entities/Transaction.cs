using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public sealed class Transaction : Entity
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public Guid AccountId { get; set; }
    public Account Account { get; set; } = default!;
}
