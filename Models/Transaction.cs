using System;

namespace LedgerForge.Models;

public class Transaction
{
    public Guid Id { get; }

    public Guid AccountId { get; }

    public TransactionType Type { get; }

    public TransactionCategory Category { get; }

    public decimal Amount { get; }

    public string Description { get; }

    public DateTime CreatedAt { get; }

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
