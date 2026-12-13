using System;
using System.Globalization;
using System.IO;
using System.Text;
using LedgerForge.Models;

namespace LedgerForge.Services;

public class CsvExportService
{
    public void ExportReport(
        FinancialReport report,
        string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);

        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException(
                "A valid file path is required."
            );
        }

        StringBuilder csv = new StringBuilder();

        // REPORT INFORMATION

        csv.AppendLine("LedgerForge Financial Report");

        csv.AppendLine(
            $"Account,{Escape(report.AccountName)}"
        );

        csv.AppendLine(
            $"Start Date,{report.StartDate:yyyy-MM-dd}"
        );

        csv.AppendLine(
            $"End Date,{report.EndDate:yyyy-MM-dd}"
        );

        csv.AppendLine();

        // FINANCIAL SUMMARY

        csv.AppendLine("Financial Summary");

        csv.AppendLine(
            $"Total Inflows,{FormatAmount(report.TotalInflows)}"
        );

        csv.AppendLine(
            $"Total Outflows,{FormatAmount(report.TotalOutflows)}"
        );

        csv.AppendLine(
            $"Net Cash Flow,{FormatAmount(report.NetCashFlow)}"
        );

        csv.AppendLine(
            $"Transaction Count,{report.TransactionCount}"
        );

        csv.AppendLine();

        // TRANSACTION HISTORY

        csv.AppendLine("Transaction History");

        csv.AppendLine(
            "Date,Type,Category,Description,Amount"
        );

        foreach (Transaction transaction in report.Transactions)
        {
            string signedAmount =
                transaction.Type == TransactionType.Deposit
                    ? FormatAmount(transaction.Amount)
                    : FormatAmount(-transaction.Amount);

            csv.AppendLine(
                $"{transaction.CreatedAt:yyyy-MM-dd}," +
                $"{transaction.Type}," +
                $"{transaction.Category}," +
                $"{Escape(transaction.Description)}," +
                $"{signedAmount}"
            );
        }

        File.WriteAllText(
            filePath,
            csv.ToString(),
            new UTF8Encoding(true)
        );
    }

    private static string FormatAmount(decimal amount)
    {
        return amount.ToString(
            "0.00",
            CultureInfo.InvariantCulture
        );
    }

    private static string Escape(string value)
    {
        // Prevent spreadsheet formula execution from imported text.
        string safeValue = value;

        if (safeValue.Length > 0 &&
            (safeValue[0] == '=' ||
             safeValue[0] == '+' ||
             safeValue[0] == '-' ||
             safeValue[0] == '@' ||
             safeValue[0] == '\t' ||
             safeValue[0] == '\r' ||
             safeValue[0] == '\n'))
        {
            safeValue = "'" + safeValue;
        }

        return "\"" + safeValue.Replace("\"", "\"\"") + "\"";
    }
}
