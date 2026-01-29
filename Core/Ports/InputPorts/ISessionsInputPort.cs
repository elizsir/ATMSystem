namespace Core.Ports.InputPorts;

public interface ISessionsInputPort
{
    Task<Guid> CreateAdminSession(string password);

    Task<Guid> CreateUserSession(Guid accountID, string password);
}