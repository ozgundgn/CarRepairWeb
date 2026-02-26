using AuthServer.Application.Features.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthServerApi.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand request)
    {
        var result = await mediator.Send(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var result = await mediator.Send(new LogoutCommand());
        return result.Success ? Ok(result) : BadRequest(result);
    }
}