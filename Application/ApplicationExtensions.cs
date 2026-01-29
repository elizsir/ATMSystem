using Application.InputPorts;
using Application.Services;
using Core.Ports.InputPorts;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(IServiceCollection services)
    {
        services.AddScoped<ISessionsInputPort, SessionsInputPort>();
        services.AddScoped<IAccountsInputPort, AccountsInputPort>();
        services.AddScoped<AccountService>();
        services.AddScoped<AuthorizationService>();
        services.AddScoped<OperationService>();
        services.AddScoped<SessionService>();

        return services;
    }
}