namespace Shared.Authentication;

public class TokenOptions
{
    public string Issuer { get; init; }
    public string Audience { get; init; }
    public string SecurityKey { get; init; }
    public TimeSpan RefreshTokenExpiration { get; init; } = TimeSpan.FromMinutes(5);
    public TimeSpan AccessTokenExpiration { get; set; } = TimeSpan.FromMinutes(5);
}