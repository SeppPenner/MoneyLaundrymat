// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ChartBuilder.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class that builds the PlantUML chart of the simulated money flow.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat;

/// <summary>
/// A class that builds the PlantUML chart of the simulated money flow.
/// </summary>
public static class ChartBuilder
{
    /// <summary>
    /// Builds the PlantUML chart of the given accounts and transactions. Every account becomes a component and
    /// every pair of accounts that exchanged money becomes one file node carrying the sum of all transactions
    /// between those two accounts in that direction.
    /// </summary>
    /// <param name="accounts">The bank accounts.</param>
    /// <param name="transactions">The bank transactions.</param>
    /// <returns>The chart as a PlantUML string.</returns>
    public static string BuildChart(IEnumerable<BankAccount> accounts, IEnumerable<BankTransaction> transactions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("@startuml");
        sb.AppendLine(string.Empty);
        sb.AppendLine("skinparam componentStyle uml2");

        foreach (var account in accounts)
        {
            if (account.AccountType is AccountType.Start)
            {
                sb.AppendLine($"component \"Start\" as Account{account.Id} {{");
                sb.AppendLine("}");
            }
            else if (account.AccountType is AccountType.End)
            {
                sb.AppendLine($"component \"End\" as Account{account.Id} {{");
                sb.AppendLine("}");
            }
            else
            {
                sb.AppendLine($"component \"Account {account.Id}\" as Account{account.Id} {{");
                sb.AppendLine("}");
            }
        }

        foreach (var group in transactions.GroupBy(t => new { From = t.FromAccountId, To = t.ToAccountId }))
        {
            var sum = group.Sum(i => i.Amount);
            sb.AppendLine($"file \"{sum} Euro\" as {group.Key.From}To{group.Key.To}");
            sb.AppendLine($"Account{group.Key.From} --> {group.Key.From}To{group.Key.To}");
            sb.AppendLine($"{group.Key.From}To{group.Key.To} --> Account{group.Key.To}");
        }

        sb.AppendLine("@enduml");

        return sb.ToString();
    }
}
