namespace Application.Dto.Response;

public record TransactionResponseDto
{
    public required decimal Amount { get; set; }
    
    public required string OperationType { get; set; }

    public required Guid AccountId { get; set; }
}