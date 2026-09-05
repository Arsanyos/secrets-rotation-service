namespace Vault.Domain.Entities.Base;

public abstract class AuditableEntity
{
    public required DateTimeOffset CreatedAt { get; private set; }
    public required DateTimeOffset UpdatedAt { get; private set; }
    public bool IsDeleted { get; private set; } // for the purpose of soft-delete
    public required DateTimeOffset DeletedAt { get; private set; }
}