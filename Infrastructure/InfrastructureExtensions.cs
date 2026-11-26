using Application.Interfaces;
using Infrastructure.Configuration;
using Infrastructure.Postgres.ExtensionMethods;
using Infrastructure.Postgres.Helpers;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services.Configure<AdminSettings>(configuration.GetSection("AdminSettings"));

        services.AddSingleton<ISystemPasswordProvider, SystemPasswordProvider>();

        string connectionString = configuration.GetConnectionString("postgres") ?? string.Empty;
        string systemPassword = configuration["AdminSettings:SystemPassword"] ?? string.Empty;

        if (string.IsNullOrEmpty(systemPassword))
            throw new ArgumentException("System password cannot be null or empty");

        if (string.IsNullOrEmpty(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty");

        DataBaseExtensions.MigrateDatabase(connectionString);
        DataBaseExtensions.UpdateSystemPassword(connectionString, systemPassword);
        
        ServiceCollectionExtensions.AddDataAccessServices(services, connectionString);

        return services;
    }
}