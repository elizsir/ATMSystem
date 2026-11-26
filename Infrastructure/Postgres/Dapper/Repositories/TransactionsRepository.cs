using Core.Entities;
using Core.Interfaces;
using Dapper;

namespace Infrastructure.Postgres.Dapper.Repositories;

public class TransactionsRepository : ITransactionsRepository
{
    private readonly DapperContext _context;

    public TransactionsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddTransactionAsync(Transaction transaction)
    {
        const string sql = """
                           INSERT INTO transactions(account_id, amount, operation)
                           VALUES(@account_id, @amount, @operation);
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@account_id", transaction.AccountId);
        parameters.Add("@amount", transaction.Amount.Value);
        parameters.Add("@operation", transaction.Type.ToString());

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
    }

    public async Task<IReadOnlyList<Transaction>> GetHistoryAsync(Guid accountId)
    {
        const string sql = """
                           SELECT account_id, amount, operation
                           FROM transactions
                           WHERE account_id = @id
                           ORDER BY created_at DESC;
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", accountId);

        using var connection = _context.CreateConnection();
        
        var history = await connection.QueryAsync<Transaction>(sql, parameters);
        
        return history.ToList().AsReadOnly();
    }
}