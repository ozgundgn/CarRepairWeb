namespace Shared.Authentication;

public class TokenOptions
{
    public string Issuer { get; init; }
    public string Audience { get; init; }
    public string SecurityKey { get; init; }
    public int RefreshTokenExpiration { get; init; }
    public int AccessTokenExpiration { get; set; }
}