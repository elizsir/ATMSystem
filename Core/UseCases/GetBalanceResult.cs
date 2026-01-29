namespace Core.UseCases;

public abstract record GetBalanceResult
{
    private GetBalanceResult() { }

    public sealed record Success(decimal Balance) : GetBalanceResult;

    public sealed record AuthorizationError() : GetBalanceResult;

    public sealed record SessionStatusDoesNotAllowError() : GetBalanceResult;
}