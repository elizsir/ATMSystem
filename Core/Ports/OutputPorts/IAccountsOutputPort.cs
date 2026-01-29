using Core.Accounts;
using Core.Ports.Models;

namespace Core.Ports.OutputPorts;

public interface IAccountsOutputPort
{
    Task AddAccount(IAccount account);

    Task<AccountDTO?> FindAccount(Guid accountID);

    Task UpdateBalance(IAccount account);

    Task<decimal> GetBalance(Guid accountID);
}