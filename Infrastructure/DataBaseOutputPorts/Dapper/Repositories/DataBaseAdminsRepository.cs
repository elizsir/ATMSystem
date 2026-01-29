using Core.Passwords;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Dapper;

namespace Infrastructure.DataBaseOutputPorts.Dapper.Repositories;

public class DataBaseAdminsRepository : IAdminsOutputPort
{
    private readonly DapperContext _context;

    public DataBaseAdminsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task AddAdminSession(AdminSession session)
    {
        string request = """
                         INSERT INTO admins(id, password)
                         VALUES(@id, @password);
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", session.ID);
        parameters.Add("@password", session.GetPassword());

        using System.Data.IDbConnection connection = _context.CreateConnection();
        await connection.ExecuteAsync(request, parameters);
    }

    public async Task<AdminSessionDTO?> FindSession(Guid sessionID)
    {
        string request = """
                         SELECT id, password
                         FROM admins
                         WHERE  id = @id;
                         """;
        var parameters = new DynamicParameters();
        parameters.Add("@id", sessionID);

        using System.Data.IDbConnection connection = _context.CreateConnection();
        AdminSessionDTO? result = await connection.QueryFirstOrDefaultAsync<AdminSessionDTO>(request, parameters);

        return result;
    }

    public async Task<bool> IsSystemPasswordRight(Password password)
    {
        string request = """
                         SELECT password
                         FROM system_password;
                         """;

        using System.Data.IDbConnection connection = _context.CreateConnection();
        string? result = await connection.ExecuteScalarAsync<string>(request);

        if (result is null || password.Value != result)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}