namespace Core.Ports.Models;

public class AdminSessionDTO
{
    public required Guid SessionID { get; set; }

    public required string Password { get; set; }
}