using Core.Interfaces;
using Infrastructure.Postgres.Dapper;
using Infrastructure.Postgres.Dapper.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Postgres.ExtensionMethods;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccessServices(IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IAdminSessionsRepository, AdminsRepository>();
        services.AddSingleton<IAccountsRepository, AccountsRepository>();
        services.AddSingleton<ITransactionsRepository, TransactionsRepository>();
        services.AddSingleton<IUserSessionsRepository, UsersRepository>();
        services.AddSingleton<DapperContext>(create => new DapperContext(connectionString));
        return services;
    }
}