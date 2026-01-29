namespace Core.Ports.Models;

public class UserSessionDTO
{
    public required Guid SessionID { get; set; }

    public required Guid AccountID { get; set; }

    public required string Password { get; set; }
}