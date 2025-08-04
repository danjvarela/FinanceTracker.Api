using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public sealed class Transaction(Guid id, decimal amount, DateTime date, TransactionType type, Category category) : Entity(id)
{
    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; } = amount;

    public DateTime Date { get; set; } = date;

    public TransactionType Type { get; set; } = type;

    public Category Category { get; set; } = category;
}
