using System.Net;
using AuthServer.Application.Features.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Responses;

namespace AuthServerApi.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.InternalServerError)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.Unauthorized)]
    public async Task<IActionResult> Login(LoginCommand request)
    {
        var result = await mediator.Send(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.InternalServerError)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.Unauthorized)]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var result = await mediator.Send(new LogoutCommand());
        return result.Success ? Ok(result) : BadRequest(result);
    }
    
    [HttpPost("create-token")]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.OK)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.BadRequest)]
    [ProducesResponseType(typeof(Response), (int)HttpStatusCode.InternalServerError)]
    public async Task<IActionResult> CreateToken(CreateTokenCommand request)
    {
        var result = await mediator.Send(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}