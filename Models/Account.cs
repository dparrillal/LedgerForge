using System;

namespace LedgerForge.Models;

public class Account
{
    // ACCOUNT PROPERTIES

    public Guid Id { get; private set; }

    public string Name { get; private set; }

    public AccountType Type { get; private set; }

    public decimal Balance { get; private set; }

    public DateTime CreatedAt { get; private set; }


    // ACCOUNT CONSTRUCTOR

    public Account(string name, AccountType type)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Account name cannot be empty."
            );
        }

        Id = Guid.NewGuid();

        Name = name.Trim();

        Type = type;

        Balance = 0m;

        CreatedAt = DateTime.UtcNow;
    }


    // DEPOSIT METHOD

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Deposit amount must be greater than zero."
            );
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "Amount cannot contain more than two decimal places."
            );
        }

        Balance = checked(Balance + amount);
    }


    // WITHDRAW METHOD

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Withdrawal amount must be greater than zero."
            );
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "Amount cannot contain more than two decimal places."
            );
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException(
                "Insufficient funds."
            );
        }

        Balance = checked(Balance - amount);
    }


    // ACCOUNT SUMMARY METHOD

    public string GetSummary()
    {
        return $"{Name} ({Type}) - Balance: {Balance:C}";
    }
}
