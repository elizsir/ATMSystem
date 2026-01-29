using Core.Ports.InputPorts;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionController : ControllerBase
{
    private readonly ISessionsInputPort _inputPort;

    public SessionController(ISessionsInputPort inputPort)
    {
        _inputPort = inputPort;
    }

    [HttpPost("admin")]
    public async Task<IActionResult> CreateAdminSession([FromBody] CreateAdminSessionRequest request)
    {
        try
        {
            Guid result = await _inputPort.CreateAdminSession(request.Password);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("user")]
    public async Task<IActionResult> CreateUserSession([FromBody] CreateUserSessionRequest request)
    {
        try
        {
            Guid result = await _inputPort.CreateUserSession(request.AccountID, request.Password);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}