using Infrastructure.DataBaseOutputPorts.ExtensionMethods;
using Infrastructure.DataBaseOutputPorts.Helpers;
using Infrastructure.InMemoryRepositoriesOutputPorts;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(IServiceCollection services, string repositoryType, string systemPassword, string connectionString)
    {
        if (string.IsNullOrEmpty(systemPassword))
        {
            throw new ArgumentException("System password cannot be null or empty");
        }

        return repositoryType switch
        {
            "DataBase" => AddDataAccessServices(services, systemPassword, connectionString),
            "InMemory" => AddInMemoryServices(services, systemPassword),
            _ => throw new NotSupportedException("Repository type is not supported"),
        };
    }

    private static IServiceCollection AddDataAccessServices(IServiceCollection services, string systemPassword, string connectionPath)
    {
        if (!string.IsNullOrEmpty(connectionPath))
        {
            DataBaseExtensions.MigrateDatabase(connectionPath);
            DataBaseExtensions.UpdateSystemPassword(connectionPath, systemPassword);
            ServiceCollectionExtensions.AddDataAccessServices(services, connectionPath);
            return services;
        }
        else
        {
            throw new ArgumentException("Connection path cannot be null or empty");
        }
    }

    private static IServiceCollection AddInMemoryServices(IServiceCollection services, string systemPassword)
    {
        return InMemoryRepositoriesExtensions.AddInMemoryRepositoriesServices(services, systemPassword);
    }
}