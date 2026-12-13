using System;
using System.Collections.Generic;
using System.Linq;
using LedgerForge.Models;

namespace LedgerForge.Services;

public class TransactionService
{
    private readonly List<Transaction> _transactions = new();
        public Transaction ProcessTransaction(
        Account account,
        TransactionType type,
        TransactionCategory category,
        decimal amount,
        string description)
    {
        if (account == null)
        {
            throw new ArgumentNullException(nameof(account));
        }

        Transaction transaction = new Transaction(
            account.Id,
            type,
            category,
            amount,
            description
        );

        if (type == TransactionType.Deposit)
        {
            account.Deposit(amount);
        }
        else if (type == TransactionType.Withdrawal)
        {
            account.Withdraw(amount);
        }
        else
        {
            throw new ArgumentException(
                "Unsupported transaction type."
            );
        }

        _transactions.Add(transaction);

        return transaction;
    }
        public IReadOnlyList<Transaction> GetTransactions(
        Guid accountId)
    {
        return _transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ToList()
            .AsReadOnly();
    }
        public decimal GetTotalDeposits(Guid accountId)
    {
        return _transactions
            .Where(t =>
                t.AccountId == accountId &&
                t.Type == TransactionType.Deposit)
            .Sum(t => t.Amount);
    }

    public decimal GetTotalWithdrawals(Guid accountId)
    {
        return _transactions
            .Where(t =>
                t.AccountId == accountId &&
                t.Type == TransactionType.Withdrawal)
            .Sum(t => t.Amount);
    }
}
