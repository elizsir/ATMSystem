using Application.Services;
using Core.Ports.InputPorts;
using Core.UseCases;

namespace Application.InputPorts;

public class AccountsInputPort : IAccountsInputPort
{
    private readonly OperationService _operationService;
    private readonly AuthorizationService _authorizationService;
    private readonly AccountService _accountService;

    public AccountsInputPort(OperationService operationService, AuthorizationService authorizationService, AccountService accountService)
    {
        _operationService = operationService;
        _authorizationService = authorizationService;
        _accountService = accountService;
    }

    public async Task<GetBalanceResult> GetBalance(Guid sessionID)
    {
        AuthorizationResult authorizationResult = await _authorizationService.Authorization(sessionID);
        GetBalanceResult result = await _operationService.GetBalance(authorizationResult);
        return result;
    }

    public async Task<AddAccountResult> AddAccount(Guid sessionID, string password)
    {
        AuthorizationResult authorizationResult = await _authorizationService.Authorization(sessionID);
        AddAccountResult result = await _accountService.AddAccount(authorizationResult, password);
        return result;
    }

    public async Task<GetHistoryResult> GetHistory(Guid sessionID)
    {
        AuthorizationResult authorizationResult = await _authorizationService.Authorization(sessionID);
        GetHistoryResult result = await _operationService.GetHistory(authorizationResult);
        return result;
    }

    public async Task<AccountsOperationResult> Withdraw(Guid sessionID, decimal amount)
    {
        AuthorizationResult authorizationResult = await _authorizationService.Authorization(sessionID);
        AccountsOperationResult result = await _operationService.Withdraw(authorizationResult, amount);
        return result;
    }

    public async Task<AccountsOperationResult> Deposit(Guid sessionID, decimal amount)
    {
        AuthorizationResult authorizationResult = await _authorizationService.Authorization(sessionID);
        AccountsOperationResult result = await _operationService.Deposit(authorizationResult, amount);
        return result;
    }
}