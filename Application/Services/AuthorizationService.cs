using Core.Accounts;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Core.UseCases;

namespace Application.Services;

public class AuthorizationService
{
    private readonly IAccountsOutputPort _accountsOutputPort;
    private readonly IAdminsOutputPort _adminsOutputPort;
    private readonly IUsersOutputPort _usersOutputPort;

    public AuthorizationService(IAccountsOutputPort accountsOutputPort, IAdminsOutputPort adminsOutputPort, IUsersOutputPort usersOutputPort)
    {
        _accountsOutputPort = accountsOutputPort;
        _adminsOutputPort = adminsOutputPort;
        _usersOutputPort = usersOutputPort;
    }

    public async Task<AuthorizationResult> Authorization(Guid sessionID)
    {
        UserSessionDTO? userSession = await _usersOutputPort.FindSession(sessionID);

        if (userSession is not null)
        {
            return await UserSessionAuthorization(new UserSession(userSession.SessionID, userSession.AccountID, userSession.Password));
        }

        AdminSessionDTO? adminSession = await _adminsOutputPort.FindSession(sessionID);
        if (adminSession is not null)
        {
            return await AdminSessionAuthorization(new AdminSession(adminSession.SessionID, adminSession.Password));
        }

        return new AuthorizationResult.SessionNotFoundError();
    }

    private async Task<AuthorizationResult> UserSessionAuthorization(UserSession userSession)
    {
        AccountDTO? account = await _accountsOutputPort.FindAccount(userSession.AccountID);
        if (account is not null)
        {
            if (userSession.IsPasswordRigth(new Account(account.Id, account.Balance, account.Password)))
            {
                return new AuthorizationResult.Success(userSession);
            }
            else
            {
                return new AuthorizationResult.WrongPasswordError();
            }
        }
        else
        {
            return new AuthorizationResult.AccountNotFoundError();
        }
    }

    private async Task<AuthorizationResult> AdminSessionAuthorization(AdminSession adminSession)
    {
        if (await adminSession.IsPasswordRight(_adminsOutputPort))
        {
            return new AuthorizationResult.Success(adminSession);
        }
        else
        {
            return new AuthorizationResult.WrongPasswordError();
        }
    }
}