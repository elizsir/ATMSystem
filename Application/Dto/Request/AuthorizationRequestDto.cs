namespace Application.Dto.Request;

public record AuthorizationRequestDto
{
    public required string Password { get; set; }
}