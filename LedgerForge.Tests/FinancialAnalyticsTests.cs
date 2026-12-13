using System;
using System.Collections.Generic;
using LedgerForge.Models;
using LedgerForge.Services;
using Xunit;

namespace LedgerForge.Tests;

public class FinancialAnalyticsTests
{
    private readonly FinancialAnalyticsService _analytics = new();

    private static List<Transaction> CreateTestTransactions()
    {
        Guid accountId = Guid.NewGuid();

        return new List<Transaction>
        {
            new Transaction(
                accountId,
                TransactionType.Deposit,
                TransactionCategory.Income,
                10000m,
                "Client payment"
            ),

            new Transaction(
                accountId,
                TransactionType.Withdrawal,
                TransactionCategory.Rent,
                2000m,
                "Office rent"
            ),

            new Transaction(
                accountId,
                TransactionType.Withdrawal,
                TransactionCategory.Payroll,
                3000m,
                "Employee payroll"
            ),

            new Transaction(
                accountId,
                TransactionType.Withdrawal,
                TransactionCategory.Utilities,
                500m,
                "Electricity"
            )
        };
    }

    [Fact]
    public void CalculateIncome_ShouldReturnCorrectTotal()
    {
        var transactions = CreateTestTransactions();

        decimal income = _analytics.CalculateIncome(transactions);

        Assert.Equal(10000m, income);
    }

    [Fact]
    public void CalculateExpenses_ShouldReturnCorrectTotal()
    {
        var transactions = CreateTestTransactions();

        decimal expenses = _analytics.CalculateExpenses(transactions);

        Assert.Equal(5500m, expenses);
    }

    [Fact]
    public void CalculateNetCashFlow_ShouldReturnCorrectAmount()
    {
        var transactions = CreateTestTransactions();

        decimal netCashFlow =
            _analytics.CalculateNetCashFlow(transactions);

        Assert.Equal(4500m, netCashFlow);
    }

    [Fact]
    public void CountTransactions_ShouldReturnCorrectCount()
    {
        var transactions = CreateTestTransactions();

        int count = _analytics.CountTransactions(transactions);

        Assert.Equal(4, count);
    }

    [Fact]
    public void SpendingByCategory_ShouldCalculateCorrectTotals()
    {
        var transactions = CreateTestTransactions();

        var spending =
            _analytics.CalculateSpendingByCategory(transactions);

        Assert.Equal(2000m, spending[TransactionCategory.Rent]);

        Assert.Equal(3000m, spending[TransactionCategory.Payroll]);

        Assert.Equal(500m, spending[TransactionCategory.Utilities]);
    }

    [Fact]
    public void EmptyTransactions_ShouldReturnZeroCashFlow()
    {
        var transactions = new List<Transaction>();

        decimal netCashFlow =
            _analytics.CalculateNetCashFlow(transactions);

        Assert.Equal(0m, netCashFlow);
    }
}
