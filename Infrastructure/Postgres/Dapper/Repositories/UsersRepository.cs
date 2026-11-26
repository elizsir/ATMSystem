using Core.Entities;
using Core.Interfaces;
using Dapper;

namespace Infrastructure.Postgres.Dapper.Repositories;

public class UsersRepository : IUserSessionsRepository
{
    private readonly DapperContext _context;

    public UsersRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task CreateUserSessionAsync(UserSession session)
    {
        const string sql = """
                           INSERT INTO users(id, account_id)
                           VALUES(@id, @account_id);
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", session.Id);
        parameters.Add("@account_id", session.AccountId);

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
    }

    public async Task<UserSession?> GetSessionAsync(Guid sessionId)
    {
        const string sql = """
                           SELECT id, account_id AS AccountId
                           FROM users
                           WHERE id = @id;
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", sessionId);

        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<UserSession>(sql, parameters);
    }
}