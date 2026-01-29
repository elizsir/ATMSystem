using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Transactions;
using Dapper;

namespace Infrastructure.DataBaseOutputPorts.Dapper.Repositories;

public class DataBaseTransactionsRepository : ITransactionsOutputPort
{
    private readonly DapperContext _context;

    public DataBaseTransactionsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddLog(ITransaction transaction)
    {
        string request = """
                      INSERT INTO transactions(account_id, amount, operation)
                      VALUES(@account_id, @amount, @operation);
                      """;
        var parameters = new DynamicParameters();
        parameters.Add("@account_id", transaction.Account.Id);
        parameters.Add("@amount", transaction.Amount.Value);
        parameters.Add("@operation", transaction.OperationName);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(request, parameters);
    }

    public async Task<IReadOnlyList<TransactionHistoryDTO>> GetHistory(Guid accountID)
    {
        string request = """
                         SELECT account_id AS AccountID, 
                                amount AS TransactionAmount,
                                operation AS TransactionName
                         FROM transactions
                         WHERE  account_id = @id;
                         """;

        var parameters = new DynamicParameters();
        parameters.Add("@id", accountID);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        IEnumerable<TransactionHistoryDTO> history = await connection.QueryAsync<TransactionHistoryDTO>(request, parameters);

        var transactions = new List<TransactionHistoryDTO>();

        foreach (TransactionHistoryDTO transaction in history)
        {
            var dto = new TransactionHistoryDTO
            {
                AccountId = transaction.AccountId,
                TransactionName = transaction.TransactionName,
                TransactionAmount = transaction.TransactionAmount,
            };
            transactions.Add(dto);
        }

        return transactions.AsReadOnly();
    }
}