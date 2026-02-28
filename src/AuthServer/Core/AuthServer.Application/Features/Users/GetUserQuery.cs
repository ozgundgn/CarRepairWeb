using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shared.Models;
using Shared.Responses;

namespace AuthServer.Application.Features.Users;

public record GetUserQuery(string Username) : IRequest<DataResponse<GetUserResponse?>>;

public class GetUserQueryHandler(UserManager<ApplicationUser> userManager) : IRequestHandler<GetUserQuery, DataResponse<GetUserResponse?>>
{
    public async Task<DataResponse<GetUserResponse?>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var applicationUser = await userManager.Users.FirstOrDefaultAsync(x => x.UserName == request.Username, cancellationToken: cancellationToken);
        if (applicationUser != null)
        {
            return DataResponse<GetUserResponse?>.SuccessDataResponse(new GetUserResponse
            {
                Id = applicationUser.Id,
                Name = applicationUser.FirstName,
                Email = applicationUser.Email,
                PhoneNumber = applicationUser.PhoneNumber,
            });
        }

        return DataResponse<GetUserResponse>.ErrorDataResponse("User not found!");
    }
}

public class GetUserResponse
{
    public string Name { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string Id { get; set; }
}