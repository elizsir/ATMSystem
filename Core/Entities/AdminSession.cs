using Core.Enums;

namespace Core.Entities;

public class AdminSession
{
    public Guid Id { get; }
    
    public Role Role { get; } = Role.Admin;

    public AdminSession(Guid id)
    {
        Id = id;
    }
}