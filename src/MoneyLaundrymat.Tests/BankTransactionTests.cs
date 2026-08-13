// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BankTransactionTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="BankTransaction" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat.Tests;

/// <summary>
/// A class to test the <see cref="BankTransaction"/> class.
/// </summary>
[TestClass]
public class BankTransactionTests
{
    /// <summary>
    /// Checks whether a new transaction keeps the values given to the constructor.
    /// </summary>
    [TestMethod]
    public void ANewTransactionKeepsTheGivenValues()
    {
        var transaction = new BankTransaction(1, 2, 12.34m);

        Assert.AreEqual(1L, transaction.FromAccountId);
        Assert.AreEqual(2L, transaction.ToAccountId);
        Assert.AreEqual(12.34m, transaction.Amount);
    }

    /// <summary>
    /// Checks whether an amount of zero is allowed. The simulation never books one, it skips such a draw, but the
    /// guard only rejects negative amounts.
    /// </summary>
    [TestMethod]
    public void ANewTransactionAcceptsAnAmountOfZero()
    {
        var transaction = new BankTransaction(1, 2, 0m);

        Assert.AreEqual(0m, transaction.Amount);
    }

    /// <summary>
    /// Checks whether a negative amount is rejected and whether the exception names the parameter it complains
    /// about. Up to version 1.0.5.0 the constructor passed nameof(amount) as the message, which left the parameter
    /// name empty.
    /// </summary>
    [TestMethod]
    public void ANewTransactionWithANegativeAmountThrowsAnArgumentException()
    {
        var exception = Assert.ThrowsExactly<ArgumentException>(() => new BankTransaction(1, 2, -0.01m));

        Assert.AreEqual("amount", exception.ParamName);
        Assert.AreNotEqual("amount", exception.Message, "The parameter name must not be used as the message.");
    }
}
