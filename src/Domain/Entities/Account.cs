using Domain.Common;

namespace Domain.Entities;


public sealed class Account(Guid id, string name) : Entity(id)
{
    public string Name { get; set; } = name;

    public decimal Balance { get; set; }
}
