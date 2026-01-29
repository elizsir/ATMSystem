using Core.Sessions;

namespace Core.UseCases;

public abstract record AuthorizationResult
{
    private AuthorizationResult() { }

    public sealed record Success(ISession Session) : AuthorizationResult;

    public sealed record WrongPasswordError() : AuthorizationResult;

    public sealed record AccountNotFoundError() : AuthorizationResult;

    public sealed record SessionNotFoundError() : AuthorizationResult;
}