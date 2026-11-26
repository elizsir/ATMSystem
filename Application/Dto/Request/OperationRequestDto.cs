using Core.Enums;

namespace Application.Dto.Request;

public record OperationRequestDto
{
    public required decimal Amount { get; set; }
    
    public required OperationType OperationType { get; set; }
}