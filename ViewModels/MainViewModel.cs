using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LedgerForge.Data;
using LedgerForge.Models;
using LedgerForge.Services;

namespace LedgerForge.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DatabaseManager _database;
    private readonly FinancialAnalyticsService _analytics = new();
    private readonly FinancialReportingService _reporting = new();
    private readonly CsvExportService _csvExporter = new();
    private readonly PdfExportService _pdfExporter = new();

    public ObservableCollection<Account> Accounts { get; } = new();
    public ObservableCollection<Transaction> Transactions { get; } = new();
    public ObservableCollection<string> CategorySummaries { get; } = new();

    public AccountType[] AccountTypes { get; } =
        Enum.GetValues<AccountType>();

    public TransactionType[] TransactionTypes { get; } =
        Enum.GetValues<TransactionType>();

    public TransactionCategory[] TransactionCategories { get; } =
        Enum.GetValues<TransactionCategory>();

    // DASHBOARD

    [ObservableProperty]
    private decimal totalBalance;

    [ObservableProperty]
    private decimal monthlyIncome;

    [ObservableProperty]
    private decimal monthlyExpenses;

    [ObservableProperty]
    private decimal netCashFlow;

    [ObservableProperty]
    private int transactionCount;

    [ObservableProperty]
    private string statusMessage = "Ready";

    // ACCOUNT CREATION

    [ObservableProperty]
    private string newAccountName = string.Empty;

    [ObservableProperty]
    private AccountType selectedAccountType = AccountType.Checking;

    // TRANSACTIONS

    [ObservableProperty]
    private Account? selectedAccount;

    [ObservableProperty]
    private TransactionType selectedTransactionType =
        TransactionType.Deposit;

    [ObservableProperty]
    private TransactionCategory selectedTransactionCategory =
        TransactionCategory.Other;

    [ObservableProperty]
    private string transactionAmount = string.Empty;

    [ObservableProperty]
    private string transactionDescription = string.Empty;

    // REPORTING

    [ObservableProperty]
    private Account? selectedReportAccount;

    [ObservableProperty]
    private DateTimeOffset? reportStartDate =
        new DateTimeOffset(
            DateTime.UtcNow.Date.AddMonths(-1),
            TimeSpan.Zero
        );

    [ObservableProperty]
    private DateTimeOffset? reportEndDate =
        new DateTimeOffset(
            DateTime.UtcNow.Date,
            TimeSpan.Zero
        );

    [ObservableProperty]
    private decimal reportInflows;

    [ObservableProperty]
    private decimal reportOutflows;

    [ObservableProperty]
    private decimal reportNetCashFlow;

    [ObservableProperty]
    private int reportTransactionCount;

    [ObservableProperty]
    private string reportStatus = "No report generated.";

    private FinancialReport? _currentReport;

    // CONSTRUCTOR

    public MainViewModel()
    {
        string databasePath = Path.Combine(
            Environment.CurrentDirectory,
            "ledgerforge.db"
        );

        _database = new DatabaseManager(databasePath);
        _database.InitializeDatabase();

        LoadAccounts();
    }

    // LOAD ACCOUNTS

    [RelayCommand]
    private void LoadAccounts()
    {
        try
        {
            Guid? selectedId = SelectedAccount?.Id;
            Guid? reportAccountId = SelectedReportAccount?.Id;

            List<Account> savedAccounts = _database.GetAllAccounts();

            Accounts.Clear();

            foreach (Account account in savedAccounts)
            {
                Accounts.Add(account);
            }

            TotalBalance = Accounts.Sum(a => a.Balance);

            SelectedAccount = Accounts.FirstOrDefault(
                a => a.Id == selectedId
            ) ?? Accounts.FirstOrDefault();

            SelectedReportAccount = Accounts.FirstOrDefault(
                a => a.Id == reportAccountId
            ) ?? Accounts.FirstOrDefault();

            LoadTransactions();
            RefreshAnalytics();

            _currentReport = null;
            ReportStatus = "Generate a report to view updated results.";

            StatusMessage =
                $"Loaded {Accounts.Count} account(s).";
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Unable to load accounts: {ex.Message}";
        }
    }

    // CREATE ACCOUNT

    [RelayCommand]
    private void CreateAccount()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewAccountName))
            {
                StatusMessage = "Please enter an account name.";
                return;
            }

            Account account = new Account(
                NewAccountName,
                SelectedAccountType
            );

            _database.SaveAccount(account);

            NewAccountName = string.Empty;

            LoadAccounts();

            SelectedAccount = Accounts.FirstOrDefault(
                a => a.Id == account.Id
            );

            StatusMessage =
                $"Account '{account.Name}' created successfully!";
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Unable to create account: {ex.Message}";
        }
    }

    // ACCOUNT SELECTION

    partial void OnSelectedAccountChanged(Account? value)
    {
        LoadTransactions();
    }

    partial void OnSelectedReportAccountChanged(Account? value)
    {
        InvalidateReport();
    }

    partial void OnReportStartDateChanged(DateTimeOffset? value)
    {
        InvalidateReport();
    }

    partial void OnReportEndDateChanged(DateTimeOffset? value)
    {
        InvalidateReport();
    }

    private void InvalidateReport()
    {
        _currentReport = null;

        ReportInflows = 0m;
        ReportOutflows = 0m;
        ReportNetCashFlow = 0m;
        ReportTransactionCount = 0;

        ReportStatus = "Report settings changed. Generate a new report.";
    }

    // LOAD TRANSACTIONS

    [RelayCommand]
    private void LoadTransactions()
    {
        try
        {
            Transactions.Clear();

            if (SelectedAccount == null)
                return;

            foreach (Transaction transaction in
                     _database.GetTransactions(SelectedAccount.Id))
            {
                Transactions.Add(transaction);
            }
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Unable to load transactions: {ex.Message}";
        }
    }

    // PROCESS TRANSACTION

    [RelayCommand]
    private void ProcessTransaction()
    {
        try
        {
            if (SelectedAccount == null)
            {
                StatusMessage = "Please select an account.";
                return;
            }

            if (!decimal.TryParse(
                TransactionAmount,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount))
            {
                StatusMessage = "Please enter a valid amount.";
                return;
            }

            if (amount <= 0 || decimal.Round(amount, 2) != amount)
            {
                StatusMessage =
                    "Enter a positive amount with no more than two decimal places.";
                return;
            }

            if (string.IsNullOrWhiteSpace(TransactionDescription))
            {
                StatusMessage = "Please enter a description.";
                return;
            }

            _database.ProcessAndSaveTransaction(
                SelectedAccount.Id,
                SelectedTransactionType,
                SelectedTransactionCategory,
                amount,
                TransactionDescription
            );

            TransactionAmount = string.Empty;
            TransactionDescription = string.Empty;

            LoadAccounts();

            StatusMessage = "Transaction processed successfully.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Transaction failed: {ex.Message}";
        }
    }

    // REFRESH ANALYTICS

    [RelayCommand]
    private void RefreshAnalytics()
    {
        try
        {
            List<Transaction> allTransactions = new();

            foreach (Account account in Accounts)
            {
                allTransactions.AddRange(
                    _database.GetTransactions(account.Id)
                );
            }

            DateTime today = DateTime.UtcNow;

            DateTime startOfMonth = new DateTime(
                today.Year,
                today.Month,
                1,
                0, 0, 0,
                DateTimeKind.Utc
            );

            DateTime endOfMonth = startOfMonth.AddMonths(1);

            List<Transaction> monthlyTransactions =
                allTransactions
                    .Where(t =>
                        t.CreatedAt >= startOfMonth &&
                        t.CreatedAt < endOfMonth)
                    .ToList();

            MonthlyIncome =
                _analytics.CalculateIncome(monthlyTransactions);

            MonthlyExpenses =
                _analytics.CalculateExpenses(monthlyTransactions);

            NetCashFlow =
                _analytics.CalculateNetCashFlow(monthlyTransactions);

            TransactionCount = monthlyTransactions.Count;

            CategorySummaries.Clear();

            var spending =
                _analytics.CalculateSpendingByCategory(
                    monthlyTransactions
                );

            foreach (var item in spending.OrderByDescending(x => x.Value))
            {
                CategorySummaries.Add(
                    $"{item.Key}: {item.Value:C}"
                );
            }
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Analytics error: {ex.Message}";
        }
    }

    // GENERATE REPORT

    [RelayCommand]
    private void GenerateReport()
    {
        try
        {
            InvalidateReport();

            if (SelectedReportAccount == null)
            {
                ReportStatus = "Please select an account.";
                return;
            }

            if (ReportStartDate == null || ReportEndDate == null)
            {
                ReportStatus = "Please select both dates.";
                return;
            }

            DateTime startDate = ReportStartDate.Value.Date;
            DateTime endDate = ReportEndDate.Value.Date;

            if (endDate < startDate)
            {
                ReportStatus =
                    "End date cannot be before start date.";
                return;
            }

            List<Transaction> transactions =
                _database.GetTransactions(SelectedReportAccount.Id);

            FinancialReport report = _reporting.GenerateReport(
                transactions,
                startDate,
                endDate,
                SelectedReportAccount.Name
            );

            _currentReport = report;

            ReportInflows = report.TotalInflows;
            ReportOutflows = report.TotalOutflows;
            ReportNetCashFlow = report.NetCashFlow;
            ReportTransactionCount = report.TransactionCount;

            ReportStatus = "Report generated successfully.";
        }
        catch (Exception ex)
        {
            ReportStatus = $"Report error: {ex.Message}";
        }
    }

    // EXPORT CSV

    [RelayCommand]
    private void ExportCsv()
    {
        try
        {
            if (_currentReport == null)
            {
                ReportStatus = "Generate a report before exporting.";
                return;
            }

            string exportDirectory = GetExportDirectory();

            string filePath = Path.Combine(
                exportDirectory,
                $"LedgerForge_Report_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.csv"
            );

            _csvExporter.ExportReport(_currentReport, filePath);

            ReportStatus = $"CSV exported successfully: {filePath}";
        }
        catch (Exception ex)
        {
            ReportStatus = $"CSV export failed: {ex.Message}";
        }
    }

    // EXPORT PDF

    [RelayCommand]
    private void ExportPdf()
    {
        try
        {
            if (_currentReport == null)
            {
                ReportStatus = "Generate a report before exporting.";
                return;
            }

            string exportDirectory = GetExportDirectory();

            string filePath = Path.Combine(
                exportDirectory,
                $"LedgerForge_Report_{DateTime.UtcNow:yyyyMMdd_HHmmss_fff}.pdf"
            );

            _pdfExporter.ExportReport(_currentReport, filePath);

            ReportStatus = $"PDF exported successfully: {filePath}";
        }
        catch (Exception ex)
        {
            ReportStatus = $"PDF export failed: {ex.Message}";
        }
    }

    // EXPORT DIRECTORY

    private static string GetExportDirectory()
    {
        string directory = Path.Combine(
            Environment.CurrentDirectory,
            "Exports"
        );

        Directory.CreateDirectory(directory);

        return directory;
    }
}
