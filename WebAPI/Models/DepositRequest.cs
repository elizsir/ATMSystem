namespace WebAPI.Models;

public record DepositRequest
{
    public required Guid SessionID { get; set; }

    public required decimal Amount { get; set; }
}