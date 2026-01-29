using Core.Accounts;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Dapper;

namespace Infrastructure.DataBaseOutputPorts.Dapper.Repositories;

public class DataBaseAccountsRepository : IAccountsOutputPort
{
    private readonly DapperContext _context;

    public DataBaseAccountsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddAccount(IAccount account)
    {
        string request = """
                         INSERT INTO accounts(id, password, balance)
                         VALUES(@id, @password, @balance);
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", account.Id);
        parameters.Add("@password", account.GetPassword());
        parameters.Add("@balance", account.Balance.Value);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(request, parameters);
    }

    public async Task<AccountDTO?> FindAccount(Guid accountID)
    {
        string request = """
                         SELECT id, balance, password
                         FROM accounts
                         WHERE  id = @id;
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", accountID);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        AccountDTO? result = await connection.QueryFirstOrDefaultAsync<AccountDTO>(request, parameters);
        return result;
    }

    public async Task UpdateBalance(IAccount account)
    {
        string request = """
                         UPDATE accounts
                         SET balance = @balance
                         WHERE id = @id;
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", account.Id);
        parameters.Add("@balance", account.Balance.Value);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(request, parameters);
    }

    public async Task<decimal> GetBalance(Guid accountID)
    {
        string request = """
                         SELECT balance
                         FROM accounts
                         WHERE  id = @id;
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", accountID);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        decimal result = await connection.QueryFirstOrDefaultAsync<decimal>(request, parameters);
        return result;
    }
}