using Core.Entities;

namespace Core.Interfaces;

public interface IAccountsRepository
{
    Task<Account> CreateAccountAsync(Account account);

    Task<Account?> GetAccountAsync(Guid accountId);

    Task<Account?> UpdateBalanceAsync(Account account);
}