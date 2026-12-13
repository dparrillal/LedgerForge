using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LedgerForge.Data;
using LedgerForge.Models;

namespace LedgerForge.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly DatabaseManager _database;

    // ACCOUNT COLLECTION

    public ObservableCollection<Account> Accounts { get; } = new();

    // TRANSACTION COLLECTION

    public ObservableCollection<Transaction> Transactions { get; } = new();

    // DROPDOWN OPTIONS

    public AccountType[] AccountTypes { get; } =
        Enum.GetValues<AccountType>();

    public TransactionType[] TransactionTypes { get; } =
        Enum.GetValues<TransactionType>();

    public TransactionCategory[] TransactionCategories { get; } =
        Enum.GetValues<TransactionCategory>();

    // DASHBOARD DATA

    [ObservableProperty]
    private decimal totalBalance;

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

            var savedAccounts = _database.GetAllAccounts();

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

    // UPDATE HISTORY WHEN ACCOUNT SELECTION CHANGES

    partial void OnSelectedAccountChanged(Account? value)
    {
        LoadTransactions();
    }

    // LOAD TRANSACTION HISTORY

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
}
