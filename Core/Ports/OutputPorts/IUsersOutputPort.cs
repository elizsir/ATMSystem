using Core.Ports.Models;
using Core.Sessions;

namespace Core.Ports.OutputPorts;

public interface IUsersOutputPort
{
    Task AddUserSession(UserSession session);

    Task<UserSessionDTO?> FindSession(Guid sessionID);
}