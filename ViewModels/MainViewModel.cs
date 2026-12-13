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

    // COLLECTIONS

    public ObservableCollection<Account> Accounts { get; } = new();

    public ObservableCollection<Transaction> Transactions { get; } = new();

    public ObservableCollection<string> CategorySummaries { get; } = new();

    // DROPDOWN OPTIONS

    public AccountType[] AccountTypes { get; } =
        Enum.GetValues<AccountType>();

    public TransactionType[] TransactionTypes { get; } =
        Enum.GetValues<TransactionType>();

    public TransactionCategory[] TransactionCategories { get; } =
        Enum.GetValues<TransactionCategory>();

    // DASHBOARD PROPERTIES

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

    // TRANSACTION FORM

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

            LoadTransactions();

            RefreshAnalytics();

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

    // ACCOUNT SELECTION CHANGED

    partial void OnSelectedAccountChanged(Account? value)
    {
        LoadTransactions();
        RefreshAnalytics();
    }

    // LOAD TRANSACTIONS

    [RelayCommand]
    private void LoadTransactions()
    {
        try
        {
            Transactions.Clear();

            if (SelectedAccount == null)
            {
                return;
            }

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

            if (amount <= 0)
            {
                StatusMessage =
                    "Transaction amount must be greater than zero.";
                return;
            }

            if (decimal.Round(amount, 2) != amount)
            {
                StatusMessage =
                    "Amounts cannot contain more than two decimal places.";
                return;
            }

            if (string.IsNullOrWhiteSpace(TransactionDescription))
            {
                StatusMessage =
                    "Please enter a transaction description.";
                return;
            }

            string accountName = SelectedAccount.Name;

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

            StatusMessage =
                $"Transaction processed successfully for {accountName}.";
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Transaction failed: {ex.Message}";
        }
    }

    // REFRESH FINANCIAL ANALYTICS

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
                0,
                0,
                0,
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

            TransactionCount =
                _analytics.CountTransactions(monthlyTransactions);

            CategorySummaries.Clear();

            var spending =
                _analytics.CalculateSpendingByCategory(
                    monthlyTransactions
                );

            foreach (var category in spending
                .OrderByDescending(item => item.Value))
            {
                CategorySummaries.Add(
                    $"{category.Key}: {category.Value:C}"
                );
            }
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"Unable to calculate analytics: {ex.Message}";
        }
    }
}
