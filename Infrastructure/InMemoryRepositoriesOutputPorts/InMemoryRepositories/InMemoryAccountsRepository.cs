using Core.Accounts;
using Core.Ports.Models;
using Core.Ports.OutputPorts;

namespace Infrastructure.InMemoryRepositoriesOutputPorts.InMemoryRepositories;

public class InMemoryAccountsRepository : IAccountsOutputPort
{
    private readonly List<AccountDTO> _accounts = new List<AccountDTO>();

    public Task AddAccount(IAccount account)
    {
        _accounts.Add(new AccountDTO
        {
            Id = account.Id,
            Balance = account.Balance.Value,
            Password = account.GetPassword(),
        });
        return Task.CompletedTask;
    }

    public Task<AccountDTO?> FindAccount(Guid accountID)
    {
        foreach (AccountDTO account in _accounts.Where(account => account.Id == accountID))
        {
            return Task.FromResult<AccountDTO?>(account);
        }

        return Task.FromResult<AccountDTO?>(null);
    }

    public Task UpdateBalance(IAccount account)
    {
        foreach (AccountDTO accountDTO in _accounts.Where(accountDTO => account.Id == accountDTO.Id))
        {
            accountDTO.Balance = account.Balance.Value;
        }

        return Task.CompletedTask;
    }

    public Task<decimal> GetBalance(Guid accountID)
    {
        foreach (AccountDTO accountDTO in _accounts.Where(accountDTO => accountDTO.Id == accountID))
        {
            return Task.FromResult<decimal>(accountDTO.Balance);
        }

        return Task.FromResult<decimal>(0);
    }
}