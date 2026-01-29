using Core.Passwords;
using Core.Ports.OutputPorts;

namespace Core.Sessions;

public class AdminSession : ISession
{
    private readonly Password _password;

    public Guid ID { get; }

    public AdminSession(Guid id, string password)
    {
        _password = new Password(password);
        ID = id;
    }

    public string GetPassword()
    {
        return _password.Value;
    }

    public async Task<bool> IsPasswordRight(IAdminsOutputPort adminsOutputPort)
    {
        return await adminsOutputPort.IsSystemPasswordRight(_password);
    }
}