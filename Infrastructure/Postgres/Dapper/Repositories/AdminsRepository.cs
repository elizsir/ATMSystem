using Core.Entities;
using Core.Interfaces;
using Dapper;

namespace Infrastructure.Postgres.Dapper.Repositories;

public class AdminsRepository : IAdminSessionsRepository
{
    private readonly DapperContext _context;

    public AdminsRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task CreateAdminSessionAsync(AdminSession session)
    {
        const string sql = """
                           INSERT INTO admins(id)
                           VALUES(@id);
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", session.Id);

        using var connection = _context.CreateConnection();
        await connection.ExecuteAsync(sql, parameters);
    }

    public async Task<AdminSession?> GetSessionAsync(Guid sessionId)
    {
        const string sql = """
                           SELECT id
                           FROM admins
                           WHERE id = @id;
                           """;
        
        var parameters = new DynamicParameters();
        parameters.Add("@id", sessionId);

        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<AdminSession>(sql, parameters);
    }
}