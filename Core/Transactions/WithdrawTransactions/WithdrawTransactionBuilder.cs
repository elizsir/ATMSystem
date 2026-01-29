using Core.Accounts;

namespace Core.Transactions.WithdrawTransactions;

public class WithdrawTransactionBuilder
{
    private decimal _amount;
    private IAccount? _account;

    public WithdrawTransactionBuilder WithAmount(decimal amount)
    {
        _amount = amount;
        return this;
    }

    public WithdrawTransactionBuilder WithAccount(IAccount account)
    {
        _account = account;
        return this;
    }

    public WithdrawTransaction Build()
    {
        if (_account != null)
        {
            return new WithdrawTransaction(_amount, _account);
        }
        else
        {
            throw new ArgumentException("Not enough parameters");
        }
    }
}