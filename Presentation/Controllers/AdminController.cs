using Application.Dto.Request;
using Application.Interfaces;
using ATMSystem.Presentation.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ATMSystem.Presentation.Controllers;

[ApiController]
[Route("api/admin")]
[AdminSessionAuthorize]
public class AdminController : ControllerBase
{
    private readonly IAccountsService _accountsService;

    public AdminController(IAccountsService accountsService)
    {
        _accountsService = accountsService;
    }

    [HttpPost("accounts")]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountRequestDto request)
    {
        var result = await _accountsService.CreateAccountAsync(request);
        return Ok(result);
    }
}