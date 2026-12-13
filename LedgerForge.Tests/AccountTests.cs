using System;
using LedgerForge.Models;
using Xunit;

namespace LedgerForge.Tests;

public class AccountTests
{
    [Fact]
    public void NewAccount_ShouldStartWithZeroBalance()
    {
        // Arrange and Act

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        // Assert

        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    public void Deposit_ShouldIncreaseBalance()
    {
        // Arrange

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        // Act

        account.Deposit(1000m);

        // Assert

        Assert.Equal(1000m, account.Balance);
    }

    [Fact]
    public void Withdraw_ShouldDecreaseBalance()
    {
        // Arrange

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        account.Deposit(1000m);

        // Act

        account.Withdraw(250m);

        // Assert

        Assert.Equal(750m, account.Balance);
    }

    [Fact]
    public void Withdraw_ShouldRejectInsufficientFunds()
    {
        // Arrange

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        account.Deposit(100m);

        // Act and Assert

        Assert.Throws<InvalidOperationException>(
            () => account.Withdraw(500m)
        );

        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Deposit_ShouldRejectNegativeAmount()
    {
        // Arrange

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        // Act and Assert

        Assert.Throws<ArgumentException>(
            () => account.Deposit(-100m)
        );

        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    public void Deposit_ShouldRejectFractionalCents()
    {
        // Arrange

        Account account = new Account(
            "Test Checking",
            AccountType.Checking
        );

        // Act and Assert

        Assert.Throws<ArgumentException>(
            () => account.Deposit(10.999m)
        );

        Assert.Equal(0m, account.Balance);
    }
}
