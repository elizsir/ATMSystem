using DbUp;
using Npgsql;
using System.Reflection;

namespace Infrastructure.DataBaseOutputPorts.Helpers;

public class DataBaseExtensions
{
    public static bool MigrateDatabase(string connectionString)
    {
        EnsureDatabase.For.PostgresqlDatabase(connectionString);

        DbUp.Engine.UpgradeEngine upgrader = DeployChanges.To
            .PostgresqlDatabase(connectionString)
            .WithScriptsEmbeddedInAssembly(
                Assembly.GetExecutingAssembly(),
                s => s.Contains("Scripts", StringComparison.OrdinalIgnoreCase) &&
                     s.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
            .LogToConsole()
            .Build();

        DbUp.Engine.DatabaseUpgradeResult result = upgrader.PerformUpgrade();

        return result.Successful;
    }

    public static void UpdateSystemPassword(string connectionString, string systemPassword)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        string request = @"
                    DELETE FROM system_password;
                    INSERT INTO system_password (password)
                    VALUES (@password)
                    ";

        using var command = new NpgsqlCommand(request, connection);
        command.Parameters.AddWithValue("@password", systemPassword);
        command.ExecuteNonQuery();
    }
}