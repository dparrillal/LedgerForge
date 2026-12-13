using System;
using LedgerForge.Models;

Console.WriteLine("LEDGERFORGE FINANCIAL ENGINE");
Console.WriteLine("============================");

Account checking = new Account(
    "Primary Checking",
    AccountType.Checking
);

Account savings = new Account(
    "Emergency Savings",
    AccountType.Savings
);

checking.Deposit(1500m);

checking.Withdraw(250m);

savings.Deposit(3000m);

Console.WriteLine();
Console.WriteLine("ACCOUNT SUMMARY");
Console.WriteLine("----------------------------");

Console.WriteLine(checking.GetSummary());
Console.WriteLine(savings.GetSummary());

Console.WriteLine();
Console.WriteLine("Testing invalid withdrawal...");

try
{
    checking.Withdraw(5000m);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Transaction rejected: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("Final checking balance:");

Console.WriteLine(checking.Balance);