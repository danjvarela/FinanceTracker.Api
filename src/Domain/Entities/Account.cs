using Domain.Common;

namespace Domain.Entities;


public sealed class Account : Entity
{
    public string Name { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}
