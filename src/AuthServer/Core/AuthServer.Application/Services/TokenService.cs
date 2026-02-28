using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthServer.Application.Features.Auth;
using AuthServer.Application.Interfaces.Services;
using AuthServer.Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shared.Models;
using TokenOptions = Shared.Authentication.TokenOptions;

namespace AuthServer.Application.Services;

public class TokenService(IOptions<TokenOptions> tokenOptions,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager) : ITokenService
{
    public async Task<TokenDto> CreateToken(ApplicationUser user, IEnumerable<string> roles)
    {
        var accessTokenExpiration = DateTime.Now.AddMinutes(tokenOptions.Value.AccessTokenExpiration);
        var refreshTokenExpiration = DateTime.Now.AddMinutes(tokenOptions.Value.RefreshTokenExpiration);
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.Value.SecurityKey));

        var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256Signature);

        var jwtSecurityToken = new JwtSecurityToken
        (
            issuer: tokenOptions.Value.Issuer,
            audience: tokenOptions.Value.Audience,
            expires: accessTokenExpiration,
            notBefore: DateTime.Now,
            claims: GetClaims(user, roles),
            signingCredentials: signingCredentials
        );

        var handler = new JwtSecurityTokenHandler();
        var token = handler.WriteToken(jwtSecurityToken);

        var tokenDto = new TokenDto
        {
            Token = token,
            AcceptTokenExpiration = accessTokenExpiration
        };

        await userManager.SetAuthenticationTokenAsync(user, "", JwtTokenNames.AccessToken, tokenDto.Token);
        return tokenDto;
    }
    private IEnumerable<Claim>? GetClaims(ApplicationUser user, IEnumerable<string> roles)
    {
        if (user.UserName == null) return null;
        var claimList = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier,user.Id),
            new(ClaimTypes.Name,user.UserName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var identityRoles = roleManager.Roles.Where(x => roles.Contains(x.Name)).ToList();

        foreach (var roleClaims in identityRoles.Select(role => roleManager.GetClaimsAsync(role).GetAwaiter().GetResult()))
        {
            claimList.AddRange(roleClaims);
        }
        var userClaims = userManager.GetClaimsAsync(user).GetAwaiter().GetResult();
        claimList.AddRange(userClaims);
        claimList.AddRange(roles.Select(x => new Claim(ClaimTypes.Role, x)));
        return claimList;

    }
}