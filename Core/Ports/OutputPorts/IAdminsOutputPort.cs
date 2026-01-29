using Core.Passwords;
using Core.Ports.Models;
using Core.Sessions;

namespace Core.Ports.OutputPorts;

public interface IAdminsOutputPort
{
    Task AddAdminSession(AdminSession session);

    Task<AdminSessionDTO?> FindSession(Guid sessionID);

    Task<bool> IsSystemPasswordRight(Password password);
}