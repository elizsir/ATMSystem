using Core.Accounts;
using Core.Balances;
using Core.UseCases;

namespace Core.Transactions;

public interface ITransaction
{
    Balance Amount { get; }

    IAccount Account { get; }

    string OperationName { get; }

    AccountsOperationResult Execute();
}