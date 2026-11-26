using Application.Dto.Request;
using Application.Dto.Response;
using Application.Interfaces;
using Core.Entities;
using Core.Interfaces;

namespace Application.Services;

public class AccountService : IAccountsService
{
    private readonly IAccountsRepository _accountsRepository;
    private readonly ISessionsService _sessionsService;

    public AccountService(IAccountsRepository accountsRepository, ISessionsService sessionsService)
    {
        _accountsRepository = accountsRepository;
        _sessionsService = sessionsService;
    }

    public async Task<AccountResponseDto> CreateAccountAsync(CreateAccountRequestDto createAccountRequestDto)
    {
        var account = await _accountsRepository.CreateAccountAsync(new Account(Guid.NewGuid(), 0, createAccountRequestDto.Name,
            createAccountRequestDto.Password));

        return new AccountResponseDto
        {
            Balance = account.Balance.Value,
            Name = account.Name,
            Id = account.Id,
        };
    }
}