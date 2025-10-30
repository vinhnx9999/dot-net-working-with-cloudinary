namespace VinhManageFiles.Infrastructure.Security;

public record JwtOptions
{
    public string SecretKey { get; init; } = string.Empty;
    public int ExpiresHours { get; init; }
}
