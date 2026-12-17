using TaskManager.Domain.Constants.ErrorCodes;
using TaskManager.Domain.Constants.ErrorMessages;
using TaskManager.Domain.Exceptions;

namespace TaskManager.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }
    public DateTime? DeletedAt { get; protected set; }
    public bool IsDeleted { get; protected set; } = false;

    protected BaseEntity()
    {
        this.Id = Guid.NewGuid();
        this.CreatedAt = TimeUtils.Now();
        this.UpdatedAt = this.CreatedAt; // as its a struct it doesnt need cloning
    }

    protected static void Validate(BaseEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (IsDateOutOfBounds(entity.CreatedAt))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidCreatedAt, EntityErrorMessages.InvalidCreatedAt);

        if (IsDateOutOfBounds(entity.UpdatedAt))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidUpdatedAt, EntityErrorMessages.InvalidUpdatedAt);

        if (entity.IsDeleted && (entity.DeletedAt is null || IsDateOutOfBounds(entity.DeletedAt.Value)))
            throw new InvalidEntityStateException(EntityErrorCodes.InvalidDeletedAt, EntityErrorMessages.InvalidDeletedAt);
    }

    protected static bool IsDateOutOfBounds(DateTime value)
        => value == DateTime.MinValue || value == DateTime.MaxValue;

    protected void Touch() => this.UpdatedAt = TimeUtils.Now();

    public void SetDeleted(bool deleted)
    {
        IsDeleted = deleted;
        DeletedAt = deleted ? TimeUtils.Now() : null;
        Touch();
    }

}
