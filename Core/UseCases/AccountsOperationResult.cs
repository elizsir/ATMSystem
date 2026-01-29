using Core.Transactions;

namespace Core.UseCases;

public abstract record AccountsOperationResult
{
    private AccountsOperationResult() { }

    public sealed record Success(ITransaction Transaction) : AccountsOperationResult;

    public sealed record NegativeBalanceFailure() : AccountsOperationResult;

    public sealed record AuthorizationError() : AccountsOperationResult;

    public sealed record SessionStatusDoesNotAllowError() : AccountsOperationResult;

    public sealed record AccountNotFoundError() : AccountsOperationResult;
}