using Application.Dto.Request;
using Application.Exceptions;
using Application.Interfaces;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services;

public class SessionService : ISessionsService
{
    private readonly IAdminSessionsRepository _adminSessionsRepo;
    private readonly IUserSessionsRepository _userSessionsRepo;
    private readonly IAccountsRepository _accountsRepo;
    private readonly ISystemPasswordProvider _passwordProvider;

    public SessionService(
        IAdminSessionsRepository adminSessionsRepo, 
        IUserSessionsRepository userSessionsRepo,
        IAccountsRepository accountsRepo,
        ISystemPasswordProvider passwordProvider)
    {
        _adminSessionsRepo = adminSessionsRepo;
        _userSessionsRepo = userSessionsRepo;
        _accountsRepo = accountsRepo;
        _passwordProvider = passwordProvider;
    }

    public async Task<Guid> CreateAdminSessionAsync(CreateAdminSessionRequestDto request)
    {
        if (request.Password != _passwordProvider.GetSystemPassword())
            throw new UnauthorizedException();

        var session = new AdminSession(Guid.NewGuid());
        await _adminSessionsRepo.CreateAdminSessionAsync(session);
        
        return session.Id;
    }

    public async Task<Guid> CreateUserSessionAsync(CreateUserSessionRequestDto request)
    {
        var account = await _accountsRepo.GetAccountAsync(request.AccountId);
        
        if (account == null)
            throw new AccountNotFoundException();

        if (account.GetPassword() != request.Password)
            throw new UnauthorizedException();
        
        var session = new UserSession(Guid.NewGuid(), account.Id);
        await _userSessionsRepo.CreateUserSessionAsync(session);

        return session.Id;
    }

    public async Task<UserSession?> GetUserSessionAsync(Guid id)
    {
        return await _userSessionsRepo.GetSessionAsync(id);
    }
}