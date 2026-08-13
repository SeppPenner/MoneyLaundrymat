// --------------------------------------------------------------------------------------------------------------------
// <copyright file="BankAccount.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The bank account model class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat;

/// <summary>
/// The bank account model class.
/// </summary>
public class BankAccount
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BankAccount"/> class.
    /// </summary>
    /// <param name="id">The identifier.</param>
    /// <param name="accountType">The account type.</param>
    public BankAccount(long id, AccountType accountType)
    {
        this.Id = id;
        this.AccountType = accountType;
    }

    /// <summary>
    /// Gets the identifier.
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// Gets the amount.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Gets the account type.
    /// </summary>
    public AccountType AccountType { get; }

    /// <summary>
    /// Adds money to the account.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the amount is negative.</exception>
    public void AddMoney(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must not be negative.");
        }

        this.Amount += amount;
    }

    /// <summary>
    /// Subtracts money from the account. Both guards throw instead of returning quietly, because every caller
    /// credits the receiving account right after this call. A silent no-op here would create money out of nothing.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the amount is negative.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the amount is above the balance of the account.</exception>
    public void SubtractMoney(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), amount, "The amount must not be negative.");
        }

        if (amount > this.Amount)
        {
            throw new InvalidOperationException($"The account {this.Id} holds {this.Amount} and cannot pay {amount}.");
        }

        this.Amount -= amount;
    }
}
