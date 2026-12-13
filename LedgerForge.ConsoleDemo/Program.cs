using System;
using System.Collections.Generic;
using System.IO;
using LedgerForge.Data;
using LedgerForge.Models;
using LedgerForge.Services;

Console.WriteLine("LEDGERFORGE REPORTING SYSTEM");
Console.WriteLine("============================");

string databasePath = Path.Combine(
    Environment.CurrentDirectory,
    "ledgerforge.db"
);

DatabaseManager database = new DatabaseManager(databasePath);

database.InitializeDatabase();

List<Account> accounts = database.GetAllAccounts();

if (accounts.Count == 0)
{
    Console.WriteLine(
        "No accounts found. Create an account first."
    );

    return;
}

Account selectedAccount = accounts[0];

Console.WriteLine(
    $"\nGenerating report for: {selectedAccount.Name}"
);

List<Transaction> transactions =
    database.GetTransactions(selectedAccount.Id);

FinancialReportingService reportingService = new();

DateTime startDate = DateTime.UtcNow.AddMonths(-1);

DateTime endDate = DateTime.UtcNow;

FinancialReport report = reportingService.GenerateReport(
    transactions,
    startDate,
    endDate,
    selectedAccount.Name
);

Console.WriteLine("\nFINANCIAL SUMMARY");
Console.WriteLine("-----------------------------");

Console.WriteLine(
    $"Total Inflows: {report.TotalInflows:C}"
);

Console.WriteLine(
    $"Total Outflows: {report.TotalOutflows:C}"
);

Console.WriteLine(
    $"Net Cash Flow: {report.NetCashFlow:C}"
);

Console.WriteLine(
    $"Transactions: {report.TransactionCount}"
);

Console.WriteLine("\nSPENDING BY CATEGORY");
Console.WriteLine("-----------------------------");

foreach (var category in report.SpendingByCategory)
{
    Console.WriteLine(
        $"{category.Key}: {category.Value:C}"
    );
}

CsvExportService csvExporter = new();

string exportPath = Path.Combine(
    Environment.CurrentDirectory,
    "LedgerForge_Report.csv"
);

csvExporter.ExportReport(
    report,
    exportPath
);

Console.WriteLine(
    $"\nReport exported successfully: {exportPath}"
);
