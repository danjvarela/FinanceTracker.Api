using Domain.Enums;

namespace Domain.Entities;

public sealed class Transaction : Entity
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Date { get; set; }

    public TransactionType Type { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public int AccountId { get; set; }
    public Account Account { get; set; } = default!;
}
