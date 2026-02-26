using MediatR;
using Microsoft.AspNetCore.Identity;
using Shared.Models;
using Shared.Responses;

namespace AuthServer.Application.Features.Users;

public record CreateUserCommand(string FirstName,string LastName,string Username, string Password,string Email) : IRequest<Response>;

public class CreateUserCommandHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<CreateUserCommand, Response>
{
    public async Task<Response> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new ApplicationUser { UserName = request.Username, FirstName = request.FirstName, LastName = request.LastName, Email = request.Email };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return new ErrorResponse(string.Join(',', result.Errors.Select(e => e.Description)));
        return new SuccessResponse();
    }
}