namespace Application.Dto.Response;

public record AccountResponseDto
{
    public required Guid Id { get; set; }
    
    public required decimal Balance { get; set; }
    
    public required string Name { get; set; }
}