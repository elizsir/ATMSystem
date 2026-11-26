using Core.Entities;

namespace Core.Interfaces;

public interface IAdminSessionsRepository
{
    Task CreateAdminSessionAsync(AdminSession session);

    Task<AdminSession?> GetSessionAsync(Guid sessionId);
}