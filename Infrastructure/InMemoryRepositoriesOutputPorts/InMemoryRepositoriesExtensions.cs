using Core.Ports.OutputPorts;
using Infrastructure.InMemoryRepositoriesOutputPorts.InMemoryRepositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.InMemoryRepositoriesOutputPorts;

public static class InMemoryRepositoriesExtensions
{
    public static IServiceCollection AddInMemoryRepositoriesServices(IServiceCollection services, string systemPassword)
    {
        services.AddSingleton<IAdminsOutputPort, InMemoryAdminsRepository>(create => new InMemoryAdminsRepository(systemPassword));
        services.AddSingleton<IAccountsOutputPort, InMemoryAccountsRepository>(create => new InMemoryAccountsRepository());
        services.AddSingleton<ITransactionsOutputPort, InMemoryTransactionsRepository>(create => new InMemoryTransactionsRepository());
        services.AddSingleton<IUsersOutputPort, InMemoryUsersRepository>(create => new InMemoryUsersRepository());
        return services;
    }
}