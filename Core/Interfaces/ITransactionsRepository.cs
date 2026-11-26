using Core.Entities;

namespace Core.Interfaces;

public interface ITransactionsRepository
{
    Task AddTransactionAsync(Transaction transaction);

    Task<IReadOnlyList<Transaction>> GetHistoryAsync(Guid accountId);
}