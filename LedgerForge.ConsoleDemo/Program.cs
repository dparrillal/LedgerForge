using System;
using LedgerForge.Models;
using LedgerForge.Services;

Console.WriteLine("LEDGERFORGE TRANSACTION SYSTEM");
Console.WriteLine("==============================");

Account businessAccount = new Account(
    "Business Checking",
    AccountType.Checking
);

TransactionService transactionService = new TransactionService();

Console.WriteLine("\nProcessing transactions...");

transactionService.ProcessTransaction(
    businessAccount,
    TransactionType.Deposit,
    TransactionCategory.Income,
    10000m,
    "Client payment"
);

transactionService.ProcessTransaction(
    businessAccount,
    TransactionType.Withdrawal,
    TransactionCategory.Rent,
    1500m,
    "Office rent"
);

transactionService.ProcessTransaction(
    businessAccount,
    TransactionType.Withdrawal,
    TransactionCategory.Payroll,
    2500m,
    "Employee payroll"
);

transactionService.ProcessTransaction(
    businessAccount,
    TransactionType.Withdrawal,
    TransactionCategory.Utilities,
    450m,
    "Monthly utilities"
);

Console.WriteLine("\nTRANSACTION HISTORY");
Console.WriteLine("------------------------------");

foreach (Transaction transaction in
         transactionService.GetTransactions(businessAccount.Id))
{
    Console.WriteLine(transaction.GetSummary());
}

Console.WriteLine("\nFINANCIAL SUMMARY");
Console.WriteLine("------------------------------");

Console.WriteLine(
    $"Account: {businessAccount.Name}"
);

Console.WriteLine(
    $"Total Deposits: {transactionService.GetTotalDeposits(businessAccount.Id):C}"
);

Console.WriteLine(
    $"Total Withdrawals: {transactionService.GetTotalWithdrawals(businessAccount.Id):C}"
);

Console.WriteLine(
    $"Current Balance: {businessAccount.Balance:C}"
);

Console.WriteLine("\nTesting invalid withdrawal...");

try
{
    transactionService.ProcessTransaction(
        businessAccount,
        TransactionType.Withdrawal,
        TransactionCategory.Equipment,
        20000m,
        "Equipment purchase"
    );
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Transaction rejected: {ex.Message}");
}

Console.WriteLine(
    $"\nFinal Balance: {businessAccount.Balance:C}"
);