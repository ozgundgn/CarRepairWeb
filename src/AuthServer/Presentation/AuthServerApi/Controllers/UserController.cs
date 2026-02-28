using System.Net;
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
    [Authorize] // uses SmartScheme (cookie or JWT)
    [ProducesResponseType(typeof(DataResponse<>), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(DataResponse<>), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(DataResponse<>), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> GetUser(string username)
    {
        var result = await mediator.Send(new GetUserQuery(username));
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> CreateUser(CreateUserCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }
}