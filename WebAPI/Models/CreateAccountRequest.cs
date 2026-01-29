namespace WebAPI.Models;

public record CreateAccountRequest
{
    public Guid SessionID { get; set; }

    public required string Password { get; set; }
}