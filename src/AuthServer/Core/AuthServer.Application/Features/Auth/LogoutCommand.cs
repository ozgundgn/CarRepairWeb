using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Models;
using Shared.Responses;

namespace AuthServer.Application.Features.Auth;

public record LogoutCommand :IRequest<Response>;
public class LogoutCommandHandler(SignInManager<ApplicationUser> signInManager) : IRequestHandler<LogoutCommand, Response>
{
    public async Task<Response> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        await signInManager.SignOutAsync();
        return  BaseResponse.SuccessResponse();
    }
}