using TaskManager.Domain.Constants;
using TaskManager.Domain.Constants.ErrorMessages;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }
    public bool IsDeleted => DeletedAt.HasValue;

    protected BaseEntity()
    {
        this.Id = Guid.NewGuid();
        this.CreatedAt = DateTime.UtcNow;
        this.UpdatedAt = DateTime.UtcNow;
    }

    protected static void Validate(BaseEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (IsOutOfBounds(entity.CreatedAt))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidCreatedAt, EntityErrorMessages.InvalidCreatedAt);

        if (IsOutOfBounds(entity.UpdatedAt))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidUpdatedAt, EntityErrorMessages.InvalidUpdatedAt);

        if (entity.IsDeleted && (entity.DeletedAt is null || IsOutOfBounds(entity.DeletedAt.Value)))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidDeletedAt, EntityErrorMessages.InvalidDeletedAt);
    }

    private static bool IsOutOfBounds(DateTime value)
        => value == DateTime.MinValue || value == DateTime.MaxValue;
}
