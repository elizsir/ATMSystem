using Application.Dto.Request;
using Core.Entities;

namespace Application.Interfaces;

public interface ISessionsService
{
    Task<Guid> CreateAdminSessionAsync(CreateAdminSessionRequestDto createAdminSessionRequestDto);

    Task<Guid> CreateUserSessionAsync(CreateUserSessionRequestDto createUserSessionRequestDto);
    
    Task<UserSession?> GetUserSessionAsync(Guid id);
}