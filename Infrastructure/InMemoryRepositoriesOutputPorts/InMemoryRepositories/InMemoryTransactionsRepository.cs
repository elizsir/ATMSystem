using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Transactions;

namespace Infrastructure.InMemoryRepositoriesOutputPorts.InMemoryRepositories;

public class InMemoryTransactionsRepository : ITransactionsOutputPort
{
    private readonly List<TransactionHistoryDTO> _transactions = new List<TransactionHistoryDTO>();

    public Task AddLog(ITransaction transaction)
    {
        _transactions.Add(new TransactionHistoryDTO
        {
            TransactionName = transaction.OperationName,
            TransactionAmount = transaction.Amount.Value,
            AccountId = transaction.Account.Id,
        });

        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TransactionHistoryDTO>> GetHistory(Guid accountID)
    {
        var result = new List<TransactionHistoryDTO>();

        foreach (TransactionHistoryDTO log in _transactions.Where(log => log.AccountId == accountID))
        {
            result.Add(log);
        }

        return Task.FromResult<IReadOnlyList<TransactionHistoryDTO>>(result);
    }
}