namespace Vault.Contracts.Secrets;

public sealed record RegisterSecretResponseDto(
    Guid PublicId,
    string Name,
    string KeyVersion,
    DateTimeOffset ExpiresAt
);