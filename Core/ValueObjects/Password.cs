namespace Core.Passwords;

public record Password
{
    public string Value { get; }

    public Password(string password)
    {
        if (!string.IsNullOrEmpty(password))
        {
            Value = password;
        }
        else
        {
            throw new ArgumentException("Password cannot be empty");
        }
    }
}