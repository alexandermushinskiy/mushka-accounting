namespace Mushka.Domain.SharedKernel.Primitives;

/// <summary>
/// Base class for entities. Identity-based equality: two entities are equal
/// when they have the same type and the same (non-default) Id.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
    public Guid Id { get; protected set; }

    public bool IsTransient() => EqualityComparer<Guid>.Default.Equals(Id, default!);

    public bool Equals(Entity? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (GetType() != other.GetType()) return false;
        if (IsTransient() || other.IsTransient()) return false;

        return EqualityComparer<Guid>.Default.Equals(Id, other.Id);
    }

    public override bool Equals(object? obj) => obj is Entity other && Equals(other);

    public override int GetHashCode() =>
        IsTransient() ? base.GetHashCode() : HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity? left, Entity? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(Entity? left, Entity? right) => !(left == right);
}
