using Application.Interfaces;
using Infrastructure.Configuration;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class SystemPasswordProvider : ISystemPasswordProvider
{
    private readonly AdminSettings _settings;
    
    public SystemPasswordProvider(IOptions<AdminSettings> options) 
    {
        _settings = options.Value;
    }

    public string GetSystemPassword() => _settings.SystemPassword;
}