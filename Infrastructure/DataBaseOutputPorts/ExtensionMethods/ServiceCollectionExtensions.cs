using Core.Ports.OutputPorts;
using Infrastructure.DataBaseOutputPorts.Dapper;
using Infrastructure.DataBaseOutputPorts.Dapper.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DataBaseOutputPorts.ExtensionMethods;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccessServices(IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IAdminsOutputPort, DataBaseAdminsRepository>();
        services.AddSingleton<IAccountsOutputPort, DataBaseAccountsRepository>();
        services.AddSingleton<ITransactionsOutputPort, DataBaseTransactionsRepository>();
        services.AddSingleton<IUsersOutputPort, DataBaseUsersRepository>();
        services.AddSingleton<DapperContext>(create => new DapperContext(connectionString));
        return services;
    }
}