namespace Core.Ports.Models;

public class TransactionHistoryDTO
{
    public required Guid AccountId { get; set; }

    public required string TransactionName { get; set; }

    public required decimal TransactionAmount { get; set; }
}