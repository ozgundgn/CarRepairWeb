using AuthServer.Application.Features.Auth;
using Shared.Models;

namespace AuthServer.Application.Interfaces.Services;

public interface ITokenService
{
     Task<TokenDto> CreateToken(ApplicationUser user, IEnumerable<string> roles);
}