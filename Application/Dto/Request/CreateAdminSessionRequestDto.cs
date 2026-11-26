namespace Application.Dto.Request;

public record CreateAdminSessionRequestDto
{
    public required string Password { get; set; }
}