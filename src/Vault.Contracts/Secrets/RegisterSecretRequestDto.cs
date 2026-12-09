namespace Vault.Contracts.Secrets;

public sealed record RegisterSecretRequestDto(
    string Name,
    DateTimeOffset ExpiresAt,
    string PlaintTextValue);