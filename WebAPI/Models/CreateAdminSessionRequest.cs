namespace WebAPI.Models;

public record CreateAdminSessionRequest
{
    public required string Password { get; set; }
}