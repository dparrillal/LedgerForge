using System;
using System.Collections.ObjectModel;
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

    public ObservableCollection<Account> Accounts { get; } = new();

    [ObservableProperty]
    private decimal totalBalance;

    [ObservableProperty]
    private string statusMessage = "Ready";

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

    [RelayCommand]
    private void LoadAccounts()
    {
        Accounts.Clear();

        foreach (Account account in _database.GetAllAccounts())
        {
            Accounts.Add(account);
        }

        TotalBalance = Accounts.Sum(a => a.Balance);

        StatusMessage = $"Loaded {Accounts.Count} account(s).";
    }
}
