// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RandomExtensionsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="RandomExtensions" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat.Tests;

/// <summary>
/// A class to test the <see cref="RandomExtensions"/> class.
/// </summary>
[TestClass]
public class RandomExtensionsTests
{
    /// <summary>
    /// The number of draws each test does. The methods are random, so a single draw would prove nothing.
    /// </summary>
    private const int Draws = 10000;

    /// <summary>
    /// Checks whether the values stay in the range the underlying <see cref="Random.NextDouble"/> promises.
    /// </summary>
    [TestMethod]
    public void NextDecimalStaysBetweenZeroAndOne()
    {
        var random = new Random(TestDataProvider.RandomSeed);

        for (var i = 0; i < Draws; i++)
        {
            var value = random.NextDecimal();

            Assert.IsTrue(value >= 0m && value < 1m, $"The value {value} is outside of [0, 1).");
        }
    }

    /// <summary>
    /// Checks whether the values stay between the given bounds.
    /// </summary>
    [TestMethod]
    public void NextDecimalBetweenBoundsStaysWithinTheBounds()
    {
        var random = new Random(TestDataProvider.RandomSeed);

        for (var i = 0; i < Draws; i++)
        {
            var value = random.NextDecimal(10m, 20m);

            Assert.IsTrue(value >= 10m && value <= 20m, $"The value {value} is outside of [10, 20].");
        }
    }

    /// <summary>
    /// Checks whether the result is rounded to two decimals by default.
    /// </summary>
    [TestMethod]
    public void NextDecimalRoundsToTwoDecimalsByDefault()
    {
        var random = new Random(TestDataProvider.RandomSeed);

        for (var i = 0; i < Draws; i++)
        {
            var value = random.NextDecimal(0m, 1000000m);

            Assert.AreEqual(Math.Round(value, 2), value, $"The value {value} carries more than two decimals.");
        }
    }

    /// <summary>
    /// Checks whether the number of decimals can be changed.
    /// </summary>
    [TestMethod]
    public void NextDecimalHonoursTheDecimalsParameter()
    {
        var random = new Random(TestDataProvider.RandomSeed);

        for (var i = 0; i < Draws; i++)
        {
            var value = random.NextDecimal(0m, 1000m, 0);

            Assert.AreEqual(Math.Round(value, 0), value, $"The value {value} is not a whole number.");
        }
    }

    /// <summary>
    /// Checks whether equal bounds return exactly that value, which is what happens once an account is empty.
    /// </summary>
    [TestMethod]
    public void NextDecimalWithEqualBoundsReturnsThatValue()
    {
        var random = new Random(TestDataProvider.RandomSeed);

        Assert.AreEqual(0m, random.NextDecimal(0m, 0m));
        Assert.AreEqual(5m, random.NextDecimal(5m, 5m));
    }

    /// <summary>
    /// Checks the invariant the simulation depends on. As long as the maximum itself carries at most two decimals,
    /// the rounding can never push the result above it. If it could, the simulation would ask an account for more
    /// money than it holds, <see cref="BankAccount.SubtractMoney"/> would silently do nothing and the receiving
    /// account would still be credited.
    /// </summary>
    [TestMethod]
    public void NextDecimalNeverExceedsAMaximumWithTwoDecimals()
    {
        var random = new Random(TestDataProvider.RandomSeed);
        var maximums = new[] { 0.01m, 0.99m, 1.05m, 123.45m, 1000000m };

        foreach (var maximum in maximums)
        {
            for (var i = 0; i < Draws; i++)
            {
                var value = random.NextDecimal(0m, maximum);

                Assert.IsTrue(value <= maximum, $"The value {value} is above the maximum {maximum}.");
            }
        }
    }
}
