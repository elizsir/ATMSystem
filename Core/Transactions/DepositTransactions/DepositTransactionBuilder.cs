using Core.Accounts;

namespace Core.Transactions.DepositTransactions;

public class DepositTransactionBuilder
{
    private decimal _amount;
    private IAccount? _account;

    public DepositTransactionBuilder WithAmount(decimal amount)
    {
        _amount = amount;
        return this;
    }

    public DepositTransactionBuilder WithAccount(IAccount account)
    {
        _account = account;
        return this;
    }

    public DepositTransaction Build()
    {
        if (_account != null)
        {
            return new DepositTransaction(_amount, _account);
        }
        else
        {
            throw new ArgumentException("Not enough parameters");
        }
    }
}