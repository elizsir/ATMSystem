using Core.Accounts;
using Core.Passwords;

namespace Core.Sessions;

public class UserSession : ISession
{
    private readonly Password _password;

    public Guid AccountID { get; }

    public Guid ID { get; }

    public UserSession(Guid id, Guid accountID, string password)
    {
        AccountID = accountID;
        ID = id;
        _password = new Password(password);
    }

    public string GetPassword()
    {
        return _password.Value;
    }

    public bool IsPasswordRigth(IAccount account)
    {
        return account.IsPasswordRight(_password);
    }
}