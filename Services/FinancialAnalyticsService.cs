using System;
using System.Collections.Generic;
using System.Linq;
using LedgerForge.Models;

namespace LedgerForge.Services;

public class FinancialAnalyticsService
{
    // CALCULATE TOTAL INCOME

    public decimal CalculateIncome(
        IEnumerable<Transaction> transactions)
    {
        return transactions
            .Where(t => t.Type == TransactionType.Deposit)
            .Sum(t => t.Amount);
    }


    // CALCULATE TOTAL EXPENSES

    public decimal CalculateExpenses(
        IEnumerable<Transaction> transactions)
    {
        return transactions
            .Where(t => t.Type == TransactionType.Withdrawal)
            .Sum(t => t.Amount);
    }


    // CALCULATE NET CASH FLOW

    public decimal CalculateNetCashFlow(
        IEnumerable<Transaction> transactions)
    {
        var transactionList = transactions.ToList();

        decimal income = CalculateIncome(transactionList);

        decimal expenses = CalculateExpenses(transactionList);

        return income - expenses;
    }


    // FILTER TRANSACTIONS BY DATE

    public List<Transaction> FilterByDateRange(
        IEnumerable<Transaction> transactions,
        DateTime startDate,
        DateTime endDate)
    {
        if (endDate.Date < startDate.Date)
        {
            throw new ArgumentException(
                "End date cannot be before start date."
            );
        }

        return transactions
            .Where(t =>
                t.CreatedAt.Date >= startDate.Date &&
                t.CreatedAt.Date <= endDate.Date)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }


    // CALCULATE SPENDING BY CATEGORY

    public Dictionary<TransactionCategory, decimal>
        CalculateSpendingByCategory(
            IEnumerable<Transaction> transactions)
    {
        return transactions
            .Where(t => t.Type == TransactionType.Withdrawal)
            .GroupBy(t => t.Category)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(t => t.Amount)
            );
    }


    // COUNT TRANSACTIONS

    public int CountTransactions(
        IEnumerable<Transaction> transactions)
    {
        return transactions.Count();
    }


    // GENERATE FINANCIAL SUMMARY

    public string GenerateSummary(
        IEnumerable<Transaction> transactions)
    {
        var transactionList = transactions.ToList();

        decimal income = CalculateIncome(transactionList);

        decimal expenses = CalculateExpenses(transactionList);

        decimal netCashFlow = income - expenses;

        int transactionCount = transactionList.Count;

        return $"""
            LEDGERFORGE FINANCIAL REPORT
            ============================

            Total Inflows: {income:C}
            Total Outflows: {expenses:C}
            Net Cash Flow: {netCashFlow:C}

            Transactions Analyzed: {transactionCount}

            ============================
            End of Report
            """;
    }
}
