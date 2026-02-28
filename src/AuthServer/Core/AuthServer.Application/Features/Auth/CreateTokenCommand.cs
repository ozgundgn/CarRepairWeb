using AuthServer.Application.Interfaces.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Models;
using Shared.Responses;

namespace AuthServer.Application.Features.Auth;

public record CreateTokenCommand(string Username, string Password) : IRequest<DataResponse<TokenDto?>>;

public class CreateTokenCommandHandler(UserManager<ApplicationUser> userManager, ITokenService tokenService) : IRequestHandler<CreateTokenCommand, DataResponse<TokenDto?>>
{
    public async Task<DataResponse<TokenDto?>> Handle(CreateTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user == null)
            return DataResponse<TokenDto?>.ErrorDataResponse("User not found!");
        var passwordCheck = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordCheck)
            return  DataResponse<TokenDto?>.ErrorDataResponse("Invalid password!");
        var roles = await userManager.GetRolesAsync(user);
        var token = await tokenService.CreateToken(user, roles);
        return DataResponse<TokenDto?>.SuccessDataResponse(token);
    }
}

public class TokenDto
{
    public string Token { get; set; }
    public DateTime AcceptTokenExpiration { get; set; }
    public string RefreshToken { get; set; }
    public DateTime RefreshTokenExpiration { get; set; }
}