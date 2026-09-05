namespace Vault.Domain.Entities;
using Vault.Domain.Entities.Base;

public class Secret : AuditableEntity
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }
    public string Name { get; set; }
    public string EncryptedSecretKey { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public string KeyVersion { get; private set; }
    public void setExpiresAt()
    {
        ExpiresAt = DateTimeOffset.UtcNow;
    }
    public void setEncryptedSecretKey(string encryptedSecretKey)
    {
        EncryptedSecretKey = encryptedSecretKey;
    }
}