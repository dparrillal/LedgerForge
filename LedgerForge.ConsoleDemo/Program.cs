using System;
using System.IO;
using LedgerForge.Data;
using LedgerForge.Models;
using LedgerForge.Services;

Console.WriteLine("LEDGERFORGE PDF REPORTING");
Console.WriteLine("=========================");

string databasePath = Path.Combine(
    Environment.CurrentDirectory,
    "ledgerforge.db"
);

DatabaseManager database = new(databasePath);

database.InitializeDatabase();

var accounts = database.GetAllAccounts();

if (accounts.Count == 0)
{
    Console.WriteLine("No accounts available.");
    return;
}

Account account = accounts[0];

var transactions = database.GetTransactions(account.Id);

FinancialReportingService reporting = new();

FinancialReport report = reporting.GenerateReport(
    transactions,
    DateTime.UtcNow.AddMonths(-1),
    DateTime.UtcNow,
    account.Name
);

string exportDirectory = Path.Combine(
    Environment.CurrentDirectory,
    "Exports"
);

Directory.CreateDirectory(exportDirectory);

string pdfPath = Path.Combine(
    exportDirectory,
    "LedgerForge_Financial_Report.pdf"
);

PdfExportService pdfExporter = new();

pdfExporter.ExportReport(report, pdfPath);

Console.WriteLine("PDF generated successfully!");
Console.WriteLine(pdfPath);
