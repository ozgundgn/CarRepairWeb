using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Models;
using Shared.Responses;

namespace AuthServer.Application.Features.Auth;

public record LoginCommand(string Username, string Password) : IRequest<Response>;

public class LoginCommandHandler(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager) : IRequestHandler<LoginCommand, Response>
{
    public async Task<Response> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByNameAsync(request.Username);
        if (user == null)
            return BaseResponse.ErrorResponse("User not found!");
        var passwordCheck = await userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordCheck)
            return  BaseResponse.ErrorResponse("Invalid password!");
        await signInManager.SignInAsync(user, false);
        return BaseResponse.SuccessResponse("Login successful!");
    }
}