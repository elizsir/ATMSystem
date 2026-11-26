using Application.Exceptions;
using Application.Interfaces;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services;

public class AuthorizationService : IAuthorizationService
{
    private readonly IUserSessionsRepository _userSessionsRepo;
    private readonly IAdminSessionsRepository _adminSessionsRepo;

    public AuthorizationService(
        IUserSessionsRepository userSessionsRepo, 
        IAdminSessionsRepository adminSessionsRepo)
    {
        _userSessionsRepo = userSessionsRepo;
        _adminSessionsRepo = adminSessionsRepo;
    }

    public async Task<UserSession> AuthorizeUserAsync(Guid sessionId)
    {
        var session = await _userSessionsRepo.GetSessionAsync(sessionId);

        if (session == null)
            throw new SessionNotFoundException();

        return session;
    }

    public async Task<AdminSession> AuthorizeAdminAsync(Guid sessionId)
    {
        var session = await _adminSessionsRepo.GetSessionAsync(sessionId);

        if (session == null)
            throw new SessionNotFoundException();

        return session;
    }
}