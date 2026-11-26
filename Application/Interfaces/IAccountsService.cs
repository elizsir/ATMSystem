using Application.Dto.Request;
using Application.Dto.Response;

namespace Application.Interfaces;

public interface IAccountsService
{
    Task<AccountResponseDto> CreateAccountAsync(CreateAccountRequestDto createAccountRequestDto);
}