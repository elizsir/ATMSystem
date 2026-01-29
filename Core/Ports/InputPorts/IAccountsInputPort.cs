using Core.UseCases;

namespace Core.Ports.InputPorts;

public interface IAccountsInputPort
{
    Task<GetBalanceResult> GetBalance(Guid sessionID);

    Task<AddAccountResult> AddAccount(Guid sessionID, string password);

    Task<GetHistoryResult> GetHistory(Guid sessionID);

    Task<AccountsOperationResult> Withdraw(Guid sessionID, decimal amount);

    Task<AccountsOperationResult> Deposit(Guid sessionID, decimal amount);
}