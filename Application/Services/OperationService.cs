using Application.Dto.Request;
using Application.Dto.Response;
using Application.Exceptions;
using Application.Interfaces;
using Core.Balances;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;

namespace Application.Services;

public class OperationService : IOperationService
{
    private readonly ITransactionsRepository _transactionsRepository;
    private readonly IAccountsRepository _accountsRepository;
    private readonly ISessionsService _sessionService;

    public OperationService(
        ITransactionsRepository transactionsRepository, 
        IAccountsRepository accountsRepository, ISessionsService sessionService)
    {
        _transactionsRepository = transactionsRepository;
        _accountsRepository = accountsRepository;
        _sessionService = sessionService;
    }

    public async Task<BalanceResponseDto> GetBalanceAsync(Guid accountId)
    {
        var account = await _accountsRepository.GetAccountAsync(accountId);
        if (account is null)
        {
            throw new AccountNotFoundException();
        }

        return new BalanceResponseDto
        {
            Balance = account.Balance.Value
        };
    }

    public async Task<HistoryResponseDto> GetHistoryAsync(Guid accountId)
    {
        var account = await _accountsRepository.GetAccountAsync(accountId);
        if (account is null)
        {
            throw new AccountNotFoundException();
        }
        
        var transactions = await _transactionsRepository.GetHistoryAsync(account.Id);
        var history = transactions.Select(t => new TransactionResponseDto
        {
            Amount = t.Amount.Value,
            OperationType = t.Type.ToString(),
            AccountId = t.AccountId
        }).ToList();

        return new HistoryResponseDto
        {
            Transactions = history
        };
    }

    public async Task<AccountResponseDto> OperationAsync(Guid accountId, OperationRequestDto request)
    {
        var account = await _accountsRepository.GetAccountAsync(accountId);
        if (account is null)
        {
            throw new AccountNotFoundException();
        }

        if (request.OperationType == OperationType.Deposit)
        {
            account.Deposit(new Balance(request.Amount));
        }
        else if (request.OperationType == OperationType.Withdraw)
        {
            account.Withdraw(new Balance(request.Amount));
        }
        else
        {
            throw new UnknownOperationType();
        }

        await _accountsRepository.UpdateBalanceAsync(account);

        var transaction = new Transaction(request.Amount, request.OperationType, account.Id);

        await _transactionsRepository.AddTransactionAsync(transaction);

        return new AccountResponseDto
        {
            Balance = account.Balance.Value,
            Name = account.Name,
            Id = account.Id
        };
    }
}