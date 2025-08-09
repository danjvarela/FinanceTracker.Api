using Domain.Enums;
using Domain.Common;

namespace Domain.Entities;

public sealed class Category(Guid id) : Entity(id)
{
    public string Name { get; set; } = string.Empty;

    public TransactionType Type { get; set; }
}
