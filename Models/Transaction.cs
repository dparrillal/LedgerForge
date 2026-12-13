using System;

namespace LedgerForge.Models;

public class Transaction
{
    // PROPERTIES

    public Guid Id { get; private set; }

    public Guid AccountId { get; }

    public TransactionType Type { get; }

    public TransactionCategory Category { get; }

    public decimal Amount { get; }

    public string Description { get; }

    public DateTime CreatedAt { get; private set; }


    // CONSTRUCTOR

    public Transaction(
        Guid accountId,
        TransactionType type,
        TransactionCategory category,
        decimal amount,
        string description)
    {
        if (accountId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid account ID is required."
            );
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException(
                "Invalid transaction type."
            );
        }

        if (!Enum.IsDefined(category))
        {
            throw new ArgumentException(
                "Invalid transaction category."
            );
        }

        if (amount <= 0)
        {
            throw new ArgumentException(
                "Transaction amount must be positive."
            );
        }

        if (decimal.Round(amount, 2) != amount)
        {
            throw new ArgumentException(
                "Amount cannot contain more than two decimal places."
            );
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Transaction description cannot be empty."
            );
        }

        Id = Guid.NewGuid();

        AccountId = accountId;

        Type = type;

        Category = category;

        Amount = amount;

        Description = description.Trim();

        CreatedAt = DateTime.UtcNow;
    }


    // RESTORE TRANSACTION FROM DATABASE

    public static Transaction Restore(
        Guid id,
        Guid accountId,
        TransactionType type,
        TransactionCategory category,
        decimal amount,
        string description,
        DateTime createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Invalid transaction ID."
            );
        }

        if (createdAt == default)
        {
            throw new ArgumentException(
                "Invalid transaction date."
            );
        }

        Transaction transaction = new Transaction(
            accountId,
            type,
            category,
            amount,
            description
        );

        transaction.Id = id;

        transaction.CreatedAt = createdAt;

        return transaction;
    }


    // TRANSACTION SUMMARY

    public string GetSummary()
    {
        string symbol = Type == TransactionType.Deposit
            ? "+"
            : "-";

        return $"{CreatedAt:yyyy-MM-dd} | " +
               $"{Category} | " +
               $"{symbol}{Amount:C} | " +
               $"{Description}";
    }
}