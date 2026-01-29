using Core.Balances;
using Core.Passwords;
using Core.Transactions;
using Core.UseCases;

namespace Core.Accounts;

public interface IAccount
{
    AccountsOperationResult Withdraw(ITransaction transaction);

    AccountsOperationResult Deposit(ITransaction transaction);

    bool IsPasswordRight(Password password);

    string GetPassword();

    Balance Balance { get; }

    Guid Id { get; }
}