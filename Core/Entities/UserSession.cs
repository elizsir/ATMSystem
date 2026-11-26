using Core.Enums;

namespace Core.Entities;

public class UserSession
{
    public Guid AccountId { get; }

    public Guid Id { get; }
    
    public Role Role { get; } = Role.User;

    public UserSession(Guid id, Guid accountId)
    {
        AccountId = accountId;
        Id = id;
    }
}