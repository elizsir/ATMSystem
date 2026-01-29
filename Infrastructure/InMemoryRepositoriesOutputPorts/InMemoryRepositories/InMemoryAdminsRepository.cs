using Core.Passwords;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;

namespace Infrastructure.InMemoryRepositoriesOutputPorts.InMemoryRepositories;

public class InMemoryAdminsRepository : IAdminsOutputPort
{
    private readonly List<AdminSessionDTO> _admins = new List<AdminSessionDTO>();

    private readonly Password _systemPassword;

    public InMemoryAdminsRepository(string systemPassword)
    {
        _systemPassword = new Password(systemPassword);
    }

    public Task AddAdminSession(AdminSession session)
    {
        _admins.Add(new AdminSessionDTO
        {
            SessionID = session.ID,
            Password = session.GetPassword(),
        });

        return Task.CompletedTask;
    }

    public Task<AdminSessionDTO?> FindSession(Guid sessionID)
    {
        foreach (AdminSessionDTO admin in _admins.Where(admin => admin.SessionID == sessionID))
        {
            return Task.FromResult<AdminSessionDTO?>(admin);
        }

        return Task.FromResult<AdminSessionDTO?>(null);
    }

    public Task<bool> IsSystemPasswordRight(Password password)
    {
        return Task.FromResult(password.Value == _systemPassword.Value);
    }
}