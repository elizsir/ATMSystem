using Core.Balances;
using Core.Enums;

namespace Core.Entities;

public class Transaction
{
    public Balance Amount { get; }
    
    public OperationType Type { get; }

    public Guid AccountId { get; }

    public Transaction(decimal amount,  OperationType type, Guid accountId)
    {
        Amount = new Balance(amount);
        Type = type;
        AccountId = accountId;
    }
}