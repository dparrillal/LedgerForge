using System;
using System.Collections.Generic;
using System.Linq;
using LedgerForge.Models;

namespace LedgerForge.Services;

public class FinancialReportingService
{
    private readonly FinancialAnalyticsService _analytics = new();

    public FinancialReport GenerateReport(
        IEnumerable<Transaction> transactions,
        DateTime startDate,
        DateTime endDate,
        string accountName)
    {
        if (transactions == null)
        {
            throw new ArgumentNullException(nameof(transactions));
        }

        if (endDate.Date < startDate.Date)
        {
            throw new ArgumentException(
                "End date cannot be before start date."
            );
        }

        List<Transaction> filteredTransactions =
            _analytics.FilterByDateRange(
                transactions,
                startDate,
                endDate
            );

        return new FinancialReport
        {
            StartDate = startDate.Date,

            EndDate = endDate.Date,

            AccountName = accountName,

            TotalInflows =
                _analytics.CalculateIncome(filteredTransactions),

            TotalOutflows =
                _analytics.CalculateExpenses(filteredTransactions),

            TransactionCount =
                filteredTransactions.Count,

            SpendingByCategory =
                _analytics.CalculateSpendingByCategory(
                    filteredTransactions
                ),

            Transactions = filteredTransactions
        };
    }
}
