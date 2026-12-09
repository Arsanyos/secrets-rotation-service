namespace Vault.Domain.Entities;

using Microsoft.VisualBasic;
using Vault.Domain.Entities.Base;

public class Secret : AuditableEntity
{
    
    internal Secret(string name, DateTimeOffset expiresAt,string mainDataKey, DateTimeOffset createTime, DateTimeOffset updateTime, DateTimeOffset deleteTime,string encryptedValue){
        Name = name;
        ExpiresAt = expiresAt;
        EncryptedValue = encryptedValue;
        KeyVersion = "1";
        GeneratePublicId();
        setCreatedAt(createTime);
        setUpdatedAt(updateTime);
        setDeletedAt(deleteTime);
    }

    public long Id { get; private set; }
    public Guid PublicId { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    // public string MainDataKey { get; private set; }
    public string EncryptedValue { get; private set; }
    public string KeyVersion { get; private set; }
    public void GeneratePublicId()
    {
        PublicId = Guid.NewGuid();
    }
    
}