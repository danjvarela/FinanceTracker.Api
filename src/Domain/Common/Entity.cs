namespace Domain.Common;

public abstract class Entity(Guid id)
{
    public Guid Id { get; protected set; } = id;

    public DateTime CreatedAt { get; set; }

    public DateTime LastUpdatedAt { get; set; }
}
