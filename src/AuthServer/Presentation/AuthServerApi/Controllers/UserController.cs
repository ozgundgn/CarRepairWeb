using AuthServer.Application.Features.Users.GetUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Responses;

namespace AuthServerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {
        public async Task<DataResponse<GetUserResponse>> GetUser(string username)
        {
            var result = await mediator.Send(new GetUserQuery(username));
            return result;
        }
    }
}