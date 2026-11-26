using Application.Dto.Request;
using Application.Dto.Response;

namespace Application.Interfaces;

public interface IOperationService 
{
    Task<BalanceResponseDto> GetBalanceAsync(Guid sessionId);
    
    Task<HistoryResponseDto> GetHistoryAsync(Guid sessionId);
    
    Task<AccountResponseDto> OperationAsync(Guid accountId, OperationRequestDto request);
}