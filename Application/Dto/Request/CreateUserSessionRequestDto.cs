namespace Application.Dto.Request;

public record CreateUserSessionRequestDto
{
    public required Guid AccountId { get; set; }

    public required string Password { get; set; }
}