using Core.Ports.Models;

namespace Core.UseCases;

public abstract record GetHistoryResult
{
    private GetHistoryResult() { }

    public sealed record Success(IReadOnlyCollection<TransactionHistoryDTO> History) : GetHistoryResult;

    public sealed record AuthorizationError() : GetHistoryResult;

    public sealed record SessionStatusDoesNotAllowError() : GetHistoryResult;
}