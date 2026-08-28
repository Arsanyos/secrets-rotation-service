namespace Vault.Domain.Entities;
using Vault.Domain.Base;

public class Secret : AuditableEntity
{
    public long Id { get; set; }
    public Guid PublicId { get; set; }
    public string Name { get; set; }
    public string Value { get; set; }
}