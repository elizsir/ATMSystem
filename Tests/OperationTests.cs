using Application.Services;
using Core.Accounts;
using Core.Ports.Models;
using Core.Ports.OutputPorts;
using Core.Sessions;
using Core.UseCases;
using NSubstitute;
using Xunit;

namespace Tests;

public class OperationTests
{
    private readonly IAccountsOutputPort _mockAccountsPort = Substitute.For<IAccountsOutputPort>();
    private readonly ITransactionsOutputPort _mockTransactionsPort = Substitute.For<ITransactionsOutputPort>();
    private readonly Guid _sessionID = Guid.NewGuid();
    private readonly Guid _accountID = Guid.NewGuid();

    [Fact]
    public async Task Should_Deposit_Success()
    {
        // Arrange
        var account = new Account(_accountID, 100, "1234");
        var session = new UserSession(_sessionID, _accountID, "1234");
        var authorizationResult = new AuthorizationResult.Success(session);
        var service = new OperationService(_mockAccountsPort, _mockTransactionsPort);

        // Act
        _mockAccountsPort.FindAccount(account.Id).Returns(new AccountDTO()
        {
            Id = account.Id,
            Balance = account.Balance.Value,
            Password = account.GetPassword(),
        });

        Account? updatedAccount = null;
        _mockAccountsPort.When(x => x.UpdateBalance(Arg.Any<Account>()))
            .Do(call => updatedAccount = call.Arg<Account>());
        _mockAccountsPort.UpdateBalance(Arg.Any<Account>()).Returns(Task.CompletedTask);

        AccountsOperationResult depositResult = await service.Deposit(authorizationResult, 50);
        _mockAccountsPort.GetBalance(_accountID)
            .Returns(_ => updatedAccount?.Balance.Value ?? 100);
        GetBalanceResult result = await service.GetBalance(authorizationResult);

        // Assert
        Assert.IsType<AccountsOperationResult.Success>(depositResult);
        Assert.IsType<GetBalanceResult.Success>(result);
        if (result is GetBalanceResult.Success success)
        {
            Assert.Equal(150, success.Balance);
        }
    }

    [Fact]
    public async Task Should_Withdraw_Success()
    {
        // Arrange
        var account = new Account(_accountID, 100, "1234");
        var session = new UserSession(_sessionID, _accountID, "1234");
        var authorizationResult = new AuthorizationResult.Success(session);
        var service = new OperationService(_mockAccountsPort, _mockTransactionsPort);

        // Act
        _mockAccountsPort.FindAccount(account.Id).Returns(new AccountDTO()
        {
            Id = account.Id,
            Balance = account.Balance.Value,
            Password = account.GetPassword(),
        });

        Account? updatedAccount = null;
        _mockAccountsPort.When(x => x.UpdateBalance(Arg.Any<Account>()))
            .Do(call => updatedAccount = call.Arg<Account>());
        _mockAccountsPort.UpdateBalance(Arg.Any<Account>()).Returns(Task.CompletedTask);

        AccountsOperationResult withdrawResult = await service.Withdraw(authorizationResult, 50);
        _mockAccountsPort.GetBalance(_accountID)
            .Returns(_ => updatedAccount?.Balance.Value ?? 100);
        GetBalanceResult result = await service.GetBalance(authorizationResult);

        // Assert
        Assert.IsType<AccountsOperationResult.Success>(withdrawResult);
        Assert.IsType<GetBalanceResult.Success>(result);
        if (result is GetBalanceResult.Success success)
        {
            Assert.Equal(50, success.Balance);
        }
    }

    [Fact]
    public async Task Should_Withdraw_Failure()
    {
        // Arrange
        var account = new Account(_accountID, 100, "1234");
        var session = new UserSession(_sessionID, _accountID, "1234");
        var authorizationResult = new AuthorizationResult.Success(session);
        var service = new OperationService(_mockAccountsPort, _mockTransactionsPort);

        // Act
        _mockAccountsPort.FindAccount(account.Id).Returns(new AccountDTO()
        {
            Id = account.Id,
            Balance = account.Balance.Value,
            Password = account.GetPassword(),
        });
        _mockAccountsPort.UpdateBalance(account).Returns(Task.CompletedTask);
        AccountsOperationResult withdrawResult = await service.Withdraw(authorizationResult, 200);

        // Assert
        Assert.IsType<AccountsOperationResult.NegativeBalanceFailure>(withdrawResult);
    }
}