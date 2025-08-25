using Domain.Enums;

namespace Domain.Entities;

public sealed class Category : Entity
{
    public string Name { get; set; } = string.Empty;

    public TransactionType Type { get; set; }
}
