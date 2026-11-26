using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ISessionsService, SessionService>();
        services.AddScoped<IAccountsService, AccountService>();
        services.AddScoped<IAuthorizationService,  AuthorizationService>();
        services.AddScoped<IOperationService,  OperationService>();

        return services;
    }
}