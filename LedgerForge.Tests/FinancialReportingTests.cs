using System;
using System.Collections.Generic;
using LedgerForge.Models;
using LedgerForge.Services;
using Xunit;

namespace LedgerForge.Tests;

public class FinancialReportingTests
{
    private readonly FinancialReportingService _reporting = new();

    [Fact]
    public void GenerateReport_ShouldCalculateCorrectTotals()
    {
        Guid accountId = Guid.NewGuid();

        var transactions = new List<Transaction>
        {
            new Transaction(
                accountId,
                TransactionType.Deposit,
                TransactionCategory.Income,
                5000m,
                "Business revenue"
            ),

            new Transaction(
                accountId,
                TransactionType.Withdrawal,
                TransactionCategory.Rent,
                1500m,
                "Office rent"
            )
        };

        FinancialReport report = _reporting.GenerateReport(
            transactions,
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1),
            "Business Checking"
        );

        Assert.Equal(5000m, report.TotalInflows);

        Assert.Equal(1500m, report.TotalOutflows);

        Assert.Equal(3500m, report.NetCashFlow);

        Assert.Equal(2, report.TransactionCount);
    }

    [Fact]
    public void GenerateReport_ShouldRejectInvalidDateRange()
    {
        var transactions = new List<Transaction>();

        DateTime startDate = new DateTime(2026, 12, 31);

        DateTime endDate = new DateTime(2026, 12, 1);

        Assert.Throws<ArgumentException>(
            () => _reporting.GenerateReport(
                transactions,
                startDate,
                endDate,
                "Test Account"
            )
        );
    }

    [Fact]
    public void GenerateReport_ShouldExcludeTransactionsOutsideDateRange()
    {
        Guid accountId = Guid.NewGuid();

        Transaction included = new Transaction(
            accountId,
            TransactionType.Deposit,
            TransactionCategory.Income,
            1000m,
            "Included transaction"
        );

        Transaction excluded = Transaction.Restore(
            Guid.NewGuid(),
            accountId,
            TransactionType.Deposit,
            TransactionCategory.Income,
            9000m,
            "Old transaction",
            DateTime.UtcNow.AddYears(-2)
        );

        var transactions = new List<Transaction>
        {
            included,
            excluded
        };

        FinancialReport report = _reporting.GenerateReport(
            transactions,
            DateTime.UtcNow.Date.AddDays(-1),
            DateTime.UtcNow.Date.AddDays(1),
            "Test Account"
        );

        Assert.Equal(1000m, report.TotalInflows);

        Assert.Equal(1, report.TransactionCount);
    }
}
