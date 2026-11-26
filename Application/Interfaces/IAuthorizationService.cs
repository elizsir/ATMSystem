using Core.Entities;

namespace Application.Interfaces;

public interface IAuthorizationService
{
    Task<UserSession> AuthorizeUserAsync(Guid sessionId);
    Task<AdminSession> AuthorizeAdminAsync(Guid sessionId);
}