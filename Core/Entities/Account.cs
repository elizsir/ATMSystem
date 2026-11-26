using Core.Balances;
using Core.Exceptions;
using Core.Passwords;

namespace Core.Entities;

public class Account
{
    private readonly Password _password;

    public Guid Id { get; }
    
    public string Name { get; }

    public Balance Balance { get; }

    public string GetPassword()
    {
        return _password.Value;
    }

    public Account(Guid id, decimal balance, string name, string password)
    {
        Balance = new Balance(balance);
        _password = new Password(password);
        Id = id;
        Name = name;
    }

    public bool IsPasswordRight(Password password)
    {
        return password.Value == _password.Value;
    }

    public void Withdraw(Balance balance)
    {
        if (!Balance.Update(-balance.Value))
        {
            throw new NegativeBalanceException();
        }
    }

    public void Deposit(Balance balance)
    {
        Balance.Update(balance.Value);
    }
}