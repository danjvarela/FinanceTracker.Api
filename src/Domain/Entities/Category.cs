using Domain.Enums;
using Domain.Common;

namespace Domain.Entities;

public sealed class Category(Guid id, string name, TransactionType type) : Entity(id)
{
    public string Name { get; set; } = name;

    public TransactionType Type { get; set; } = type;
}
