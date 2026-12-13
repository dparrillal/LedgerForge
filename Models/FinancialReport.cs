using System;
using System.Collections.Generic;

namespace LedgerForge.Models;

public class FinancialReport
{
    public DateTime StartDate { get; init; }

    public DateTime EndDate { get; init; }

    public string AccountName { get; init; } = string.Empty;

    public decimal TotalInflows { get; init; }

    public decimal TotalOutflows { get; init; }

    public decimal NetCashFlow => TotalInflows - TotalOutflows;

    public int TransactionCount { get; init; }

    public Dictionary<TransactionCategory, decimal>
        SpendingByCategory { get; init; } = new();

    public List<Transaction> Transactions { get; init; } = new();
}
