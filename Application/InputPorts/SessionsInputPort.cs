using Application.Services;
using Core.Ports.InputPorts;

namespace Application.InputPorts;

public class SessionsInputPort : ISessionsInputPort
{
    private readonly SessionService _sessionService;

    public SessionsInputPort(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public async Task<Guid> CreateAdminSession(string password)
    {
        Guid result = await _sessionService.CreateAdminSession(password);
        return await Task.FromResult(result);
    }

    public async Task<Guid> CreateUserSession(Guid accountID, string password)
    {
        Guid result = await _sessionService.CreateUserSession(accountID, password);
        return await Task.FromResult(result);
    }
}