using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;
using LedgerForge.Models;

namespace LedgerForge.Data;

public class DatabaseManager
{
    private readonly string _connectionString;


    // DATABASE CONSTRUCTOR

    public DatabaseManager(string databasePath)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        };

        _connectionString = builder.ToString();
    }


    // INITIALIZE DATABASE

    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Accounts
            (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Type INTEGER NOT NULL,
                Balance TEXT NOT NULL,
                CreatedAt TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Transactions
            (
                Id TEXT PRIMARY KEY,
                AccountId TEXT NOT NULL,
                Type INTEGER NOT NULL,
                Category INTEGER NOT NULL,
                Amount TEXT NOT NULL,
                Description TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,

                FOREIGN KEY (AccountId)
                REFERENCES Accounts(Id)
            );
            """;

        command.ExecuteNonQuery();
    }


    // TEST DATABASE CONNECTION

    public bool TestConnection()
    {
        try
        {
            using var connection = new SqliteConnection(
                _connectionString
            );

            connection.Open();

            return connection.State ==
                System.Data.ConnectionState.Open;
        }
        catch (SqliteException)
        {
            return false;
        }
    }


    // SAVE ACCOUNT

    public void SaveAccount(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Accounts
            (Id, Name, Type, Balance, CreatedAt)
            VALUES
            ($id, $name, $type, $balance, $createdAt);
            """;

        command.Parameters.AddWithValue(
            "$id", account.Id.ToString()
        );

        command.Parameters.AddWithValue(
            "$name", account.Name
        );

        command.Parameters.AddWithValue(
            "$type", (int)account.Type
        );

        command.Parameters.AddWithValue(
            "$balance",
            account.Balance.ToString(
                CultureInfo.InvariantCulture
            )
        );

        command.Parameters.AddWithValue(
            "$createdAt",
            account.CreatedAt.ToString("O")
        );

        command.ExecuteNonQuery();
    }


    // GET ACCOUNT BY ID

    public Account? GetAccount(Guid accountId)
    {
        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Name, Type, Balance, CreatedAt
            FROM Accounts
            WHERE Id = $id;
            """;

        command.Parameters.AddWithValue(
            "$id", accountId.ToString()
        );

        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            return null;
        }

        return Account.Restore(
            Guid.Parse(reader.GetString(0)),
            reader.GetString(1),
            (AccountType)reader.GetInt32(2),
            decimal.Parse(
                reader.GetString(3),
                CultureInfo.InvariantCulture
            ),
            DateTime.Parse(
                reader.GetString(4),
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind
            )
        );
    }


    // GET ALL ACCOUNTS

    public List<Account> GetAllAccounts()
    {
        List<Account> accounts = new();

        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Name, Type, Balance, CreatedAt
            FROM Accounts
            ORDER BY Name;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Account account = Account.Restore(
                Guid.Parse(reader.GetString(0)),
                reader.GetString(1),
                (AccountType)reader.GetInt32(2),
                decimal.Parse(
                    reader.GetString(3),
                    CultureInfo.InvariantCulture
                ),
                DateTime.Parse(
                    reader.GetString(4),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind
                )
            );

            accounts.Add(account);
        }

        return accounts;
    }


    // PROCESS AND SAVE TRANSACTION

    public Transaction ProcessAndSaveTransaction(
        Guid accountId,
        TransactionType type,
        TransactionCategory category,
        decimal amount,
        string description)
    {
        Transaction transaction = new Transaction(
            accountId,
            type,
            category,
            amount,
            description
        );

        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var databaseTransaction =
            connection.BeginTransaction();


        // GET CURRENT BALANCE

        using var selectCommand = connection.CreateCommand();

        selectCommand.Transaction = databaseTransaction;

        selectCommand.CommandText = """
            SELECT Balance
            FROM Accounts
            WHERE Id = $accountId;
            """;

        selectCommand.Parameters.AddWithValue(
            "$accountId",
            accountId.ToString()
        );

        object? result = selectCommand.ExecuteScalar();

        if (result == null)
        {
            throw new InvalidOperationException(
                "Account not found."
            );
        }

        decimal currentBalance = decimal.Parse(
            (string)result,
            CultureInfo.InvariantCulture
        );


        // CALCULATE NEW BALANCE

        decimal newBalance;

        if (type == TransactionType.Deposit)
        {
            newBalance = checked(currentBalance + amount);
        }
        else if (type == TransactionType.Withdrawal)
        {
            if (amount > currentBalance)
            {
                throw new InvalidOperationException(
                    "Insufficient funds."
                );
            }

            newBalance = checked(currentBalance - amount);
        }
        else
        {
            throw new ArgumentException(
                "Unsupported transaction type."
            );
        }


        // UPDATE ACCOUNT BALANCE

        using var updateCommand = connection.CreateCommand();

        updateCommand.Transaction = databaseTransaction;

        updateCommand.CommandText = """
            UPDATE Accounts
            SET Balance = $balance
            WHERE Id = $accountId;
            """;

        updateCommand.Parameters.AddWithValue(
            "$balance",
            newBalance.ToString(
                CultureInfo.InvariantCulture
            )
        );

        updateCommand.Parameters.AddWithValue(
            "$accountId",
            accountId.ToString()
        );

        int updatedRows = updateCommand.ExecuteNonQuery();

        if (updatedRows != 1)
        {
            throw new InvalidOperationException(
                "Account balance update failed."
            );
        }


        // SAVE TRANSACTION RECORD

        using var insertCommand = connection.CreateCommand();

        insertCommand.Transaction = databaseTransaction;

        insertCommand.CommandText = """
            INSERT INTO Transactions
            (
                Id,
                AccountId,
                Type,
                Category,
                Amount,
                Description,
                CreatedAt
            )
            VALUES
            (
                $id,
                $accountId,
                $type,
                $category,
                $amount,
                $description,
                $createdAt
            );
            """;

        insertCommand.Parameters.AddWithValue(
            "$id",
            transaction.Id.ToString()
        );

        insertCommand.Parameters.AddWithValue(
            "$accountId",
            transaction.AccountId.ToString()
        );

        insertCommand.Parameters.AddWithValue(
            "$type",
            (int)transaction.Type
        );

        insertCommand.Parameters.AddWithValue(
            "$category",
            (int)transaction.Category
        );

        insertCommand.Parameters.AddWithValue(
            "$amount",
            transaction.Amount.ToString(
                CultureInfo.InvariantCulture
            )
        );

        insertCommand.Parameters.AddWithValue(
            "$description",
            transaction.Description
        );

        insertCommand.Parameters.AddWithValue(
            "$createdAt",
            transaction.CreatedAt.ToString("O")
        );

        insertCommand.ExecuteNonQuery();


        // COMMIT DATABASE TRANSACTION

        databaseTransaction.Commit();

        return transaction;
    }


    // GET SAVED TRANSACTIONS

    public List<Transaction> GetTransactions(Guid accountId)
    {
        List<Transaction> transactions = new();

        using var connection = new SqliteConnection(
            _connectionString
        );

        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                Id,
                AccountId,
                Type,
                Category,
                Amount,
                Description,
                CreatedAt
            FROM Transactions
            WHERE AccountId = $accountId
            ORDER BY CreatedAt DESC, Id DESC;
            """;

        command.Parameters.AddWithValue(
            "$accountId",
            accountId.ToString()
        );

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Transaction transaction = Transaction.Restore(
                Guid.Parse(reader.GetString(0)),
                Guid.Parse(reader.GetString(1)),
                (TransactionType)reader.GetInt32(2),
                (TransactionCategory)reader.GetInt32(3),
                decimal.Parse(
                    reader.GetString(4),
                    CultureInfo.InvariantCulture
                ),
                reader.GetString(5),
                DateTime.Parse(
                    reader.GetString(6),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind
                )
            );

            transactions.Add(transaction);
        }

        return transactions;
    }
}
