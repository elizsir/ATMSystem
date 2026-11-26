using Application.Dto.Request;
using Application.Interfaces;
using ATMSystem.Presentation.Filters;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ATMSystem.Presentation.Controllers;

[ApiController]
[Route("api/operations")]
[UserSessionAuthorize]
public class OperationsController : ControllerBase
{
    private readonly IOperationService _operationService;

    public OperationsController(IOperationService operationService)
    {
        _operationService = operationService;
    }

    [HttpPost]
    public async Task<IActionResult> Operation([FromBody] OperationRequestDto request)
    {
        var session = (UserSession)HttpContext.Items["Session"]!;

        var result = await _operationService.OperationAsync(session.AccountId, request);
    
        return Ok(result);
    }
}