namespace Vault.Domain.Entities.Base;

public abstract class AuditableEntity
{
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public bool IsDeleted { get; set; } // for the purpose of soft-delete
    public DateTimeOffset DeletedAt { get; set; }
}