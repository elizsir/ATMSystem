using Application.Dto.Request;
using Application.Interfaces;
using Application.Services;
using Core.Entities;
using Core.Enums;
using Core.Exceptions;
using Core.Interfaces;
using NSubstitute;
using Xunit;

namespace Tests;

public class OperationTests
{
    private readonly IAccountsRepository _mockAccountsRepo = Substitute.For<IAccountsRepository>();
    private readonly ITransactionsRepository _mockTransactionsRepo = Substitute.For<ITransactionsRepository>();
    private readonly ISessionsService _mockSessionsService = Substitute.For<ISessionsService>();
    
    private readonly Guid _sessionId = Guid.NewGuid();
    private readonly Guid _accountId = Guid.NewGuid();

    [Fact]
    public async Task Should_Deposit_Success()
    {
        // Arrange
        var account = new Account(_accountId, 100, "Name", "1234");
        var session = new UserSession(_sessionId, _accountId);
        
        var service = new OperationService(_mockTransactionsRepo, _mockAccountsRepo, _mockSessionsService);
        
        _mockSessionsService.GetUserSessionAsync(_sessionId).Returns(session);
        _mockAccountsRepo.GetAccountAsync(_accountId).Returns(account);
        _mockAccountsRepo.UpdateBalanceAsync(Arg.Any<Account>())!.Returns(Task.FromResult(account));

        var request = new OperationRequestDto
        {
            Amount = 50,
            OperationType = OperationType.Deposit
        };

        // Act
        var result = await service.OperationAsync(account.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(150, result.Balance);
        
        await _mockTransactionsRepo.Received(1).AddTransactionAsync(Arg.Is<Transaction>(t => 
            t.Amount.Value == 50 && t.Type == OperationType.Deposit));
    }

    [Fact]
    public async Task Should_Withdraw_Success()
    {
        // Arrange
        var account = new Account(_accountId, 100, "Name", "1234");
        var session = new UserSession(_sessionId, _accountId);
        var service = new OperationService(_mockTransactionsRepo, _mockAccountsRepo, _mockSessionsService);

        _mockSessionsService.GetUserSessionAsync(_sessionId).Returns(session);
        _mockAccountsRepo.GetAccountAsync(_accountId).Returns(account);
        _mockAccountsRepo.UpdateBalanceAsync(Arg.Any<Account>())!.Returns(Task.FromResult(account));

        var request = new OperationRequestDto
        {
            Amount = 50,
            OperationType = OperationType.Withdraw
        };

        // Act
        var result = await service.OperationAsync(account.Id, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(50, result.Balance);
        
        await _mockTransactionsRepo.Received(1).AddTransactionAsync(Arg.Is<Transaction>(t => 
            t.Amount.Value == 50 && t.Type == OperationType.Withdraw));
    }

    [Fact]
    public async Task Should_Withdraw_Failure_When_InsufficientFunds()
    {
        // Arrange
        var account = new Account(_accountId, 100, "Name", "1234");
        var session = new UserSession(_sessionId, _accountId);
        var service = new OperationService( _mockTransactionsRepo, _mockAccountsRepo,_mockSessionsService);

        _mockSessionsService.GetUserSessionAsync(_sessionId).Returns(session);
        _mockAccountsRepo.GetAccountAsync(_accountId).Returns(account);

        var request = new OperationRequestDto
        {
            Amount = 200,
            OperationType = OperationType.Withdraw
        };

        // Act & Assert
        await Assert.ThrowsAsync<NegativeBalanceException>(() => 
            service.OperationAsync(account.Id, request));
        await _mockTransactionsRepo.DidNotReceive().AddTransactionAsync(Arg.Any<Transaction>());
    }
}