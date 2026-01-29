using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;

namespace Infrastructure.InMemoryRepositoriesOutputPorts.InMemoryRepositories;

public class InMemoryUsersRepository : IUsersOutputPort
{
    private readonly List<UserSessionDTO> _userSessions = new List<UserSessionDTO>();

    public Task AddUserSession(UserSession session)
    {
        _userSessions.Add(new UserSessionDTO
        {
            SessionID = session.ID,
            AccountID = session.AccountID,
            Password = session.GetPassword(),
        });

        return Task.CompletedTask;
    }

    public Task<UserSessionDTO?> FindSession(Guid sessionID)
    {
        foreach (UserSessionDTO session in _userSessions.Where(session => session.SessionID == sessionID))
        {
            return Task.FromResult<UserSessionDTO?>(session);
        }

        return Task.FromResult<UserSessionDTO?>(null);
    }
}