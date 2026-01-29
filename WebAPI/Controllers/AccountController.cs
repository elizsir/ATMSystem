using Core.Ports.InputPorts;
using Core.UseCases;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/accounts")]
public class AccountController : ControllerBase
{
    private readonly IAccountsInputPort _inputPort;

    public AccountController(IAccountsInputPort inputPort)
    {
        _inputPort = inputPort;
    }

    [HttpGet("balance/{sessionID:guid}")]
    public async Task<IActionResult> GetBalance(Guid sessionID)
    {
        try
        {
            GetBalanceResult result = await _inputPort.GetBalance(sessionID);
            return result switch
            {
                GetBalanceResult.Success success => Ok(success.Balance),
                GetBalanceResult.AuthorizationError => Unauthorized(),
                _ => BadRequest(),
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("create")]
    public async Task<IActionResult> AddAccount([FromBody] CreateAccountRequest request)
    {
        try
        {
            AddAccountResult result = await _inputPort.AddAccount(request.SessionID, request.Password);
            return result switch
            {
                AddAccountResult.Success success => Ok(success.ID),
                AddAccountResult.AuthorizationError => Unauthorized(),
                _ => BadRequest(),
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request)
    {
        try
        {
            AccountsOperationResult result = await _inputPort.Deposit(request.SessionID, request.Amount);

            return result switch
            {
                AccountsOperationResult.Success => Ok(),
                AccountsOperationResult.AuthorizationError => Unauthorized(),
                _ => BadRequest(),
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request)
    {
        try
        {
            AccountsOperationResult result = await _inputPort.Withdraw(request.SessionID, request.Amount);

            return result switch
            {
                AccountsOperationResult.Success => Ok(),
                AccountsOperationResult.AuthorizationError => Unauthorized(),
                _ => BadRequest(),
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("history/{sessionID:guid}")]
    public async Task<IActionResult> GetHistory(Guid sessionID)
    {
        try
        {
            GetHistoryResult result = await _inputPort.GetHistory(sessionID);
            return result switch
            {
                GetHistoryResult.Success success => Ok(success.History),
                GetHistoryResult.AuthorizationError => Unauthorized(),
                _ => BadRequest(),
            };
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}