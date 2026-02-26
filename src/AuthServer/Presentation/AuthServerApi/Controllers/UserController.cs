using AuthServer.Application.Features.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Responses;

namespace AuthServerApi.Controllers;

[Route("api/users")]
[ApiController]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetUser(string username)
    {
        var httpContextUserName = HttpContext.User.Identity?.Name;
        var result = await mediator.Send(new GetUserQuery(username));
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse), 200)]
    [ProducesResponseType(typeof(ErrorResponse), 400)]
    public async Task<IActionResult> CreateUser(CreateUserCommand command)
    {
        var result=await mediator.Send(command);
        return Ok(result);
    }
}