// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The seed used wherever a test needs a <see cref="Random"/> that behaves the same on every run.
    /// </summary>
    public const int RandomSeed = 42;

    /// <summary>
    /// Gets the <see cref="List{T}"/> of <see cref="BankAccount"/>s used in the chart tests. It is the shape the
    /// program produces, one start account, one normal account in the middle and one end account.
    /// </summary>
    /// <returns>A <see cref="List{T}"/> of <see cref="BankAccount"/>s.</returns>
    public static List<BankAccount> GetAccounts()
    {
        return new List<BankAccount>
        {
            new BankAccount(1, AccountType.Start),
            new BankAccount(2, AccountType.Normal),
            new BankAccount(3, AccountType.End)
        };
    }

    /// <summary>
    /// Gets the <see cref="List{T}"/> of <see cref="BankTransaction"/>s used in the chart tests. The first two
    /// transactions share the same pair of accounts, so that the grouping in the chart can be checked.
    /// </summary>
    /// <returns>A <see cref="List{T}"/> of <see cref="BankTransaction"/>s.</returns>
    public static List<BankTransaction> GetTransactions()
    {
        return new List<BankTransaction>
        {
            new BankTransaction(1, 2, 100.50m),
            new BankTransaction(1, 2, 99.50m),
            new BankTransaction(2, 3, 200.00m)
        };
    }
}
