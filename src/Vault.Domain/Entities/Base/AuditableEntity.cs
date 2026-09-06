namespace Vault.Domain.Entities.Base;

public abstract class AuditableEntity
{
    public  DateTimeOffset CreatedAt { get; private set; }
    public  DateTimeOffset UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; } // for the purpose of soft-delete
    public DateTimeOffset DeletedAt { get; private set; }

    public void setCreatedAt(DateTimeOffset creationTime)
    {
        CreatedAt = creationTime;
    }
    public void setUpdatedAt(DateTimeOffset updateTime)
    {
        UpdatedAt = updateTime;
    }

    public void setDeletedAt(DateTimeOffset deletionTime)
    {
        DeletedAt = deletionTime;
    }
}