using Core.Ports.Models;
using Core.Transactions;

namespace Core.Ports.OutputPorts;

public interface ITransactionsOutputPort
{
    Task AddLog(ITransaction transaction);

    Task<IReadOnlyList<TransactionHistoryDTO>> GetHistory(Guid accountID);
}