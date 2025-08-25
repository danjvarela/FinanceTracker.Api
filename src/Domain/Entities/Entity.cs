namespace Domain.Entities;

public abstract class Entity
{
    public Guid Id { get; protected set; }

    public DateTime CreatedAt { get; set; }

    public DateTime LastUpdatedAt { get; set; }
}
