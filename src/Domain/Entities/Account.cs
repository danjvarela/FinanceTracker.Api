using Domain.Common;

namespace Domain.Entities;


public sealed class Account(Guid id) : Entity(id)
{
    public string Name { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}
