using Core.Accounts;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Core.UseCases;

namespace Application.Services;

public class AccountService
{
    private readonly IAccountsOutputPort _accountsOutputPort;

    public AccountService(IAccountsOutputPort accountsOutputPort)
    {
        _accountsOutputPort = accountsOutputPort;
    }

    public async Task<AddAccountResult> AddAccount(AuthorizationResult authorizationResult, string password)
    {
        if (authorizationResult is AuthorizationResult.Success(ISession session))
        {
            if (session is AdminSession adminSession)
            {
                var account = new Account(Guid.NewGuid(), 0, password);
                await _accountsOutputPort.AddAccount(account);
                return new AddAccountResult.Success(account.Id);
            }
            else
            {
                return new AddAccountResult.SessionStatusDoesNotAllowError();
            }
        }
        else
        {
            return new AddAccountResult.AuthorizationError();
        }
    }
}