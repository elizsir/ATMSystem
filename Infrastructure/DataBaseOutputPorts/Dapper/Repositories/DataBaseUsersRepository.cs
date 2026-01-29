using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Dapper;

namespace Infrastructure.DataBaseOutputPorts.Dapper.Repositories;

public class DataBaseUsersRepository : IUsersOutputPort
{
    private readonly DapperContext _context;

    public DataBaseUsersRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddUserSession(UserSession session)
    {
        string request = """
                         INSERT INTO users(id, account_id, password)
                         VALUES(@id, @account_id, @password);
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", session.ID);
        parameters.Add("@account_id", session.AccountID);
        parameters.Add("@password", session.GetPassword());

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(request, parameters);
    }

    public async Task<UserSessionDTO?> FindSession(Guid sessionID)
    {
        string request = """
                         SELECT id, account_id AS accountID, password
                         FROM users
                         WHERE  id = @id;
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", sessionID);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        UserSessionDTO? result = await connection.QueryFirstOrDefaultAsync<UserSessionDTO>(request, parameters);

        return result;
    }
}