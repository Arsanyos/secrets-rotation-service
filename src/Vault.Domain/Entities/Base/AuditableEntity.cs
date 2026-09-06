namespace Vault.Domain.Entities.Base;

public abstract class AuditableEntity
{
    public  DateTimeOffset CreatedAt { get; private set; }
    public  DateTimeOffset UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; } // for the purpose of soft-delete
    public DateTimeOffset DeletedAt { get; private set; }

    public setCreatedAt(creationTime)
    {
        CreatedAt = creationTime;
    }
    public setUpdatedAt(updateTime)
    {
        UpdatedAt = updateTime
    }

    public setDeletedAt(deletionTime)
    {
        DeletedAt = deletionTime
    }
}