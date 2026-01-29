using Core.Accounts;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Core.Transactions;
using Core.Transactions.DepositTransactions;
using Core.Transactions.WithdrawTransactions;
using Core.UseCases;

namespace Application.Services;

public class OperationService
{
    private readonly IAccountsOutputPort _accountsOutputPort;
    private readonly ITransactionsOutputPort _transactionsOutputPort;

    public OperationService(IAccountsOutputPort accountsOutputPort, ITransactionsOutputPort transactionsOutputPort)
    {
        _accountsOutputPort = accountsOutputPort;
        _transactionsOutputPort = transactionsOutputPort;
    }

    public async Task<AccountsOperationResult> Deposit(AuthorizationResult authorizationResult, decimal amount)
    {
        if (authorizationResult is AuthorizationResult.Success(ISession session))
        {
            if (session is UserSession userSession)
            {
                AccountDTO? accountDTO = await _accountsOutputPort.FindAccount(userSession.AccountID);
                if (accountDTO is null)
                {
                    return new AccountsOperationResult.AccountNotFoundError();
                }
                else
                {
                    var account = new Account(accountDTO.Id, accountDTO.Balance, accountDTO.Password);

                    ITransaction transaction = new DepositTransactionBuilder()
                        .WithAccount(account)
                        .WithAmount(amount)
                        .Build();

                    if (account.Deposit(transaction) is AccountsOperationResult.Success)
                    {
                        await _accountsOutputPort.UpdateBalance(account);
                        await _transactionsOutputPort.AddLog(transaction);
                        return new AccountsOperationResult.Success(transaction);
                    }
                    else
                    {
                        return new AccountsOperationResult.NegativeBalanceFailure();
                    }
                }
            }
            else
            {
                return new AccountsOperationResult.SessionStatusDoesNotAllowError();
            }
        }
        else
        {
            return new AccountsOperationResult.AuthorizationError();
        }
    }

    public async Task<AccountsOperationResult> Withdraw(AuthorizationResult authorizationResult, decimal amount)
    {
        if (authorizationResult is AuthorizationResult.Success(ISession session))
        {
            if (session is UserSession userSession)
            {
                AccountDTO? accountDTO = await _accountsOutputPort.FindAccount(userSession.AccountID);
                if (accountDTO is null)
                {
                    return new AccountsOperationResult.AccountNotFoundError();
                }
                else
                {
                    var account = new Account(accountDTO.Id, accountDTO.Balance, accountDTO.Password);

                    ITransaction transaction = new WithdrawTransactionBuilder()
                        .WithAccount(account)
                        .WithAmount(amount)
                        .Build();

                    if (account.Withdraw(transaction) is AccountsOperationResult.Success)
                    {
                        await _accountsOutputPort.UpdateBalance(account);
                        await _transactionsOutputPort.AddLog(transaction);
                        return new AccountsOperationResult.Success(transaction);
                    }
                    else
                    {
                        return new AccountsOperationResult.NegativeBalanceFailure();
                    }
                }
            }
            else
            {
                return new AccountsOperationResult.SessionStatusDoesNotAllowError();
            }
        }
        else
        {
            return new AccountsOperationResult.AuthorizationError();
        }
    }

    public async Task<GetBalanceResult> GetBalance(AuthorizationResult authorizationResult)
    {
        if (authorizationResult is AuthorizationResult.Success(ISession session))
        {
            if (session is UserSession userSession)
            {
                decimal result = await _accountsOutputPort.GetBalance(userSession.AccountID);
                return new GetBalanceResult.Success(result);
            }
            else
            {
                return new GetBalanceResult.SessionStatusDoesNotAllowError();
            }
        }
        else
        {
            return new GetBalanceResult.AuthorizationError();
        }
    }

    public async Task<GetHistoryResult> GetHistory(AuthorizationResult authorizationResult)
    {
        if (authorizationResult is AuthorizationResult.Success(ISession session))
        {
            if (session is UserSession userSession)
            {
                IReadOnlyCollection<TransactionHistoryDTO> result = await _transactionsOutputPort.GetHistory(userSession.AccountID);
                return new GetHistoryResult.Success(result);
            }
            else
            {
                return new GetHistoryResult.SessionStatusDoesNotAllowError();
            }
        }
        else
        {
            return new GetHistoryResult.AuthorizationError();
        }
    }
}