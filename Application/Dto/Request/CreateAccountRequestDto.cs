namespace Application.Dto.Request;

public record CreateAccountRequestDto
{
    public required string Name { get; set; }

    public required string Password { get; set; }
}