using Core.Entities;
using Core.Interfaces;
using Dapper;

namespace Infrastructure.Postgres.Dapper.Repositories;

public class AccountsRepository : IAccountsRepository
{
    private readonly DapperContext _context;

    public AccountsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Account> CreateAccountAsync(Account account)
    {
        const string sql = """
                           INSERT INTO accounts(id, balance, name, password)
                           VALUES(@id, @balance, @name, @password, );
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", account.Id);
        parameters.Add("@name", account.Name);
        parameters.Add("@password", account.GetPassword());
        parameters.Add("@balance", account.Balance.Value);

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
        
        return account;
    }

    public async Task<Account?> GetAccountAsync(Guid accountId)
    {
        const string sql = """
                           SELECT id, balance, name, password 
                           FROM accounts
                           WHERE id = @id;
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", accountId);

        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Account>(sql, parameters);
    }

    public async Task<Account?> UpdateBalanceAsync(Account account)
    {
        const string sql = """
                           UPDATE accounts
                           SET balance = @balance
                           WHERE id = @id;
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", account.Id);
        parameters.Add("@balance", account.Balance.Value);

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
        
        return account;
    }
}