namespace Vault.Domain.Interfaces;

public interface IUnitOfWork
{
    Task<int>? SaveChangesAsync(CancellationToken cancellationToken = default);
}