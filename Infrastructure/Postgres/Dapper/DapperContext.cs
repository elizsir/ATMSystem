using System.Data;
using Npgsql;

namespace Infrastructure.Postgres.Dapper;

public class DapperContext
{
    private readonly string _connection;

    public DapperContext(string connection)
    {
        _connection = connection;
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connection);
}