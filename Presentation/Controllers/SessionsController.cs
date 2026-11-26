using Application.Dto.Request;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ATMSystem.WebAPI.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController : ControllerBase
{
    private readonly ISessionsService _sessionsService;

    public SessionsController(ISessionsService sessionsService)
    {
        _sessionsService = sessionsService;
    }

    [HttpPost("user")]
    public async Task<IActionResult> LoginUser([FromBody] CreateUserSessionRequestDto request)
    {
        var sessionId = await _sessionsService.CreateUserSessionAsync(request);
        return Ok(new { SessionId = sessionId });
    }

    [HttpPost("admin")]
    public async Task<IActionResult> LoginAdmin([FromBody] CreateAdminSessionRequestDto request)
    {
        var sessionId = await _sessionsService.CreateAdminSessionAsync(request);
        return Ok(new { SessionId = sessionId });
    }
}