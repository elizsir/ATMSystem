namespace Core.UseCases;

public abstract record AddAccountResult
{
    private AddAccountResult() { }

    public sealed record Success(Guid ID) : AddAccountResult;

    public sealed record AuthorizationError() : AddAccountResult;

    public sealed record SessionStatusDoesNotAllowError() : AddAccountResult;
}