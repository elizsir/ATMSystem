namespace Core.Balances;

public record Balance
{
    public decimal Value { get; private set; }

    public Balance(decimal value)
    {
        if (value >= 0)
        {
            Value = value;
        }
        else
        {
            throw new ArgumentException("Value cannot be negative");
        }
    }

    public bool Update(decimal newValue)
    {
        if (Value + newValue >= 0)
        {
            Value += newValue;
            return true;
        }
        else
        {
            return false;
        }
    }
}