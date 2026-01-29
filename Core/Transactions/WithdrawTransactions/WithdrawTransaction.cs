using Core.Accounts;
using Core.Balances;
using Core.UseCases;

namespace Core.Transactions.WithdrawTransactions;

public class WithdrawTransaction : ITransaction
{
    public Balance Amount { get; }

    public IAccount Account { get; }

    public string OperationName { get; } = "Withdraw";

    public WithdrawTransaction(decimal amount, IAccount account)
    {
        Account = account;
        Amount = new Balance(amount);
    }

    public AccountsOperationResult Execute()
    {
        return Account.Withdraw(this);
    }
}