using Core.Accounts;
using Core.Balances;
using Core.UseCases;

namespace Core.Transactions.DepositTransactions;

public class DepositTransaction : ITransaction
{
    public Balance Amount { get; }

    public IAccount Account { get; }

    public string OperationName { get; } = "Deposit";

    public DepositTransaction(decimal amount, IAccount account)
    {
        Account = account;
        Amount = new Balance(amount);
    }

    public AccountsOperationResult Execute()
    {
        return Account.Deposit(this);
    }
}