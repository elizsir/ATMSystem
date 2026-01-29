using Core.Balances;
using Core.Passwords;
using Core.Transactions;
using Core.UseCases;

namespace Core.Accounts;

public class Account : IAccount
{
    private readonly Password _password;

    public Guid Id { get; }

    public Balance Balance { get; }

    public string GetPassword()
    {
        return _password.Value;
    }

    public Account(Guid id, decimal balance, string password)
    {
        Balance = new Balance(balance);
        _password = new Password(password);
        Id = id;
    }

    public bool IsPasswordRight(Password password)
    {
        return password.Value == _password.Value;
    }

    public AccountsOperationResult Withdraw(ITransaction transaction)
    {
        if (Balance.Update(-transaction.Amount.Value))
        {
            return new AccountsOperationResult.Success(transaction);
        }
        else
        {
            return new AccountsOperationResult.NegativeBalanceFailure();
        }
    }

    public AccountsOperationResult Deposit(ITransaction transaction)
    {
        if (Balance.Update(transaction.Amount.Value))
        {
            return new AccountsOperationResult.Success(transaction);
        }
        else
        {
            return new AccountsOperationResult.NegativeBalanceFailure();
        }
    }
}