namespace Application.Dto.Response;

public record BalanceResponseDto
{
    public required decimal Balance { get; set; }
}