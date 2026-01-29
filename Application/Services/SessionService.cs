using Core.Ports.OutputPorts;
using Core.Sessions;

namespace Application.Services;

public class SessionService
{
    private readonly IAdminsOutputPort _adminsOutputPort;
    private readonly IUsersOutputPort _usersOutputPort;

    public SessionService(IAdminsOutputPort adminsOutputPort, IUsersOutputPort usersOutputPort)
    {
        _adminsOutputPort = adminsOutputPort;
        _usersOutputPort = usersOutputPort;
    }

    public async Task<Guid> CreateUserSession(Guid id, string password)
    {
        var session = new UserSession(Guid.NewGuid(), id, password);
        await _usersOutputPort.AddUserSession(session);

        return session.ID;
    }

    public async Task<Guid> CreateAdminSession(string password)
    {
        var session = new AdminSession(Guid.NewGuid(), password);
        await _adminsOutputPort.AddAdminSession(session);

        return session.ID;
    }
}