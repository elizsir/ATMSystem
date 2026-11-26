using Core.Entities;

namespace Core.Interfaces;

public interface IUserSessionsRepository
{
    Task CreateUserSessionAsync(UserSession session);

    Task<UserSession?> GetSessionAsync(Guid sessionId);
}