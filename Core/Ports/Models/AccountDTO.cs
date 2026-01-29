namespace Core.Ports.Models;

public class AccountDTO
{
    public required Guid Id { get; set; }

    public required decimal Balance { get; set; }

    public required string Password { get; set; }
}