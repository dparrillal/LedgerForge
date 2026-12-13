using System;
using System.IO;
using LedgerForge.Data;
using LedgerForge.Models;

Console.WriteLine("LEDGERFORGE PERSISTENT TRANSACTION SYSTEM");
Console.WriteLine("=========================================");

string databasePath = Path.Combine(
    Environment.CurrentDirectory,
    "ledgerforge.db"
);

DatabaseManager database = new DatabaseManager(databasePath);

database.InitializeDatabase();

List<Account> accounts = database.GetAllAccounts();

Account account;

if (accounts.Count == 0)
{
    account = new Account(
        "Business Checking",
        AccountType.Checking
    );

    database.SaveAccount(account);

    Console.WriteLine("New account created.");
}
else
{
    account = accounts[0];

    Console.WriteLine("Existing account loaded.");
}

Console.WriteLine($"\nAccount: {account.Name}");
Console.WriteLine($"Starting Balance: {account.Balance:C}");

Console.WriteLine("\nProcessing transactions...");

database.ProcessAndSaveTransaction(
    account.Id,
    TransactionType.Deposit,
    TransactionCategory.Income,
    10000m,
    "Client payment"
);

database.ProcessAndSaveTransaction(
    account.Id,
    TransactionType.Withdrawal,
    TransactionCategory.Rent,
    1500m,
    "Office rent"
);

database.ProcessAndSaveTransaction(
    account.Id,
    TransactionType.Withdrawal,
    TransactionCategory.Payroll,
    2500m,
    "Employee payroll"
);

Console.WriteLine("\nSaved transaction history:");

foreach (Transaction transaction in
         database.GetTransactions(account.Id))
{
    Console.WriteLine(transaction.GetSummary());
}

Account? updatedAccount = database.GetAccount(account.Id);

if (updatedAccount != null)
{
    Console.WriteLine(
        $"\nUpdated Balance: {updatedAccount.Balance:C}"
    );
}