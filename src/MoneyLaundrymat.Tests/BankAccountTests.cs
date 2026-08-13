// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BankAccountTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="BankAccount" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat.Tests;

/// <summary>
/// A class to test the <see cref="BankAccount"/> class.
/// </summary>
[TestClass]
public class BankAccountTests
{
    /// <summary>
    /// Checks whether a new account keeps the values given to the constructor and starts without money.
    /// </summary>
    [TestMethod]
    public void ANewAccountKeepsTheGivenValuesAndStartsEmpty()
    {
        var account = new BankAccount(7, AccountType.End);

        Assert.AreEqual(7L, account.Id);
        Assert.AreEqual(AccountType.End, account.AccountType);
        Assert.AreEqual(0m, account.Amount);
    }

    /// <summary>
    /// Checks whether adding money raises the amount.
    /// </summary>
    [TestMethod]
    public void AddMoneyRaisesTheAmount()
    {
        var account = new BankAccount(1, AccountType.Normal);

        account.AddMoney(100.25m);
        account.AddMoney(0.75m);

        Assert.AreEqual(101m, account.Amount);
    }

    /// <summary>
    /// Checks whether a negative amount is ignored instead of being added as a subtraction.
    /// </summary>
    [TestMethod]
    public void AddMoneyIgnoresANegativeAmount()
    {
        var account = new BankAccount(1, AccountType.Normal);
        account.AddMoney(50m);

        account.AddMoney(-10m);

        Assert.AreEqual(50m, account.Amount);
    }

    /// <summary>
    /// Checks whether subtracting money lowers the amount.
    /// </summary>
    [TestMethod]
    public void SubtractMoneyLowersTheAmount()
    {
        var account = new BankAccount(1, AccountType.Normal);
        account.AddMoney(100m);

        account.SubtractMoney(40.50m);

        Assert.AreEqual(59.50m, account.Amount);
    }

    /// <summary>
    /// Checks whether the whole balance can be taken out, which is what ends the first loop of the simulation.
    /// </summary>
    [TestMethod]
    public void SubtractMoneyAcceptsTheCompleteBalance()
    {
        var account = new BankAccount(1, AccountType.Start);
        account.AddMoney(1000000m);

        account.SubtractMoney(1000000m);

        Assert.AreEqual(0m, account.Amount);
    }

    /// <summary>
    /// Checks whether a negative amount is ignored instead of being subtracted as an addition.
    /// </summary>
    [TestMethod]
    public void SubtractMoneyIgnoresANegativeAmount()
    {
        var account = new BankAccount(1, AccountType.Normal);
        account.AddMoney(50m);

        account.SubtractMoney(-10m);

        Assert.AreEqual(50m, account.Amount);
    }

    /// <summary>
    /// Checks whether an amount above the balance leaves the account untouched. The method fails silently here, it
    /// returns without a hint, which is why the simulation must never ask for more than the account holds.
    /// </summary>
    [TestMethod]
    public void SubtractMoneyIgnoresAnAmountAboveTheBalance()
    {
        var account = new BankAccount(1, AccountType.Normal);
        account.AddMoney(50m);

        account.SubtractMoney(50.01m);

        Assert.AreEqual(50m, account.Amount, "An amount above the balance must not change the account.");
    }
}
