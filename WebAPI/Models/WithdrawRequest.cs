namespace WebAPI.Models;

public record WithdrawRequest
{
    public required Guid SessionID { get; set; }

    public required decimal Amount { get; set; }
}