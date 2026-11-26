using Application.Interfaces;
using ATMSystem.Presentation.Filters;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ATMSystem.Presentation.Controllers;

[ApiController]
[Route("api/account")]
[UserSessionAuthorize]
public class AccountController : ControllerBase
{
    private readonly IOperationService _operationService;

    public AccountController(IOperationService operationService)
    {
        _operationService = operationService;
    }

    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        var session = (UserSession)HttpContext.Items["Session"]!;
        
        var result = await _operationService.GetBalanceAsync(session.AccountId);
        return Ok(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory()
    {
        var session = (UserSession)HttpContext.Items["Session"]!;
        
        var result = await _operationService.GetHistoryAsync(session.AccountId);
        return Ok(result);
    }
}