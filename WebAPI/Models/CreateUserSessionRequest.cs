namespace WebAPI.Models;

public record CreateUserSessionRequest
{
    public required Guid AccountID { get; set; }

    public required string Password { get; set; }
}