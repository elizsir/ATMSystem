namespace Application.Dto.Response;

public record HistoryResponseDto
{
    public required IReadOnlyCollection<TransactionResponseDto> Transactions { get; set; }
}