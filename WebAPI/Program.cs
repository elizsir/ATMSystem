using Application;
using Infrastructure;

namespace WebAPI;

public class Program
{
    public static void Main()
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.Configuration.AddConfiguration(configuration);

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        ApplicationExtensions.AddApplicationServices(builder.Services);

        string repositoryType = configuration["RepositoryType"] ?? string.Empty;
        string connectionString = configuration.GetConnectionString("postgres") ?? string.Empty;
        string systemPassword = configuration["SystemPassword"] ?? string.Empty;

        InfrastructureExtensions.AddInfrastructureServices(builder.Services, repositoryType, systemPassword, connectionString);

        WebApplication app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.MapControllers();
        app.Run();
    }
}