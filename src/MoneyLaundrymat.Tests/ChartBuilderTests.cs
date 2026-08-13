// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ChartBuilderTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="ChartBuilder" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoneyLaundrymat.Tests;

/// <summary>
/// A class to test the <see cref="ChartBuilder"/> class.
/// </summary>
[TestClass]
public class ChartBuilderTests
{
    /// <summary>
    /// Checks whether the chart is wrapped in the PlantUML markers and carries the skin parameter, because
    /// PlantUML rejects the file otherwise.
    /// </summary>
    [TestMethod]
    public void BuildChartIsWrappedInThePlantUmlMarkers()
    {
        var chart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), TestDataProvider.GetTransactions());

        StringAssert.StartsWith(chart, "@startuml");
        StringAssert.Contains(chart, "skinparam componentStyle uml2");
        StringAssert.EndsWith(chart, $"@enduml{Environment.NewLine}");
    }

    /// <summary>
    /// Checks whether every account becomes a component and whether the start and the end account are named after
    /// their type while the others are numbered.
    /// </summary>
    [TestMethod]
    public void BuildChartWritesOneComponentPerAccount()
    {
        var chart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), TestDataProvider.GetTransactions());

        StringAssert.Contains(chart, "component \"Start\" as Account1 {");
        StringAssert.Contains(chart, "component \"Account 2\" as Account2 {");
        StringAssert.Contains(chart, "component \"End\" as Account3 {");
    }

    /// <summary>
    /// Checks whether several transactions between the same two accounts end up as one node holding their sum.
    /// </summary>
    [TestMethod]
    public void BuildChartSumsTheTransactionsOfTheSamePair()
    {
        var chart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), TestDataProvider.GetTransactions());

        StringAssert.Contains(chart, $"file \"{200.00m} Euro\" as 1To2");
        StringAssert.Contains(chart, "Account1 --> 1To2");
        StringAssert.Contains(chart, "1To2 --> Account2");
    }

    /// <summary>
    /// Checks whether the two directions between the same pair of accounts stay apart instead of being netted
    /// against each other.
    /// </summary>
    [TestMethod]
    public void BuildChartKeepsBothDirectionsApart()
    {
        var accounts = new List<BankAccount>
        {
            new BankAccount(1, AccountType.Normal),
            new BankAccount(2, AccountType.Normal)
        };
        var transactions = new List<BankTransaction>
        {
            new BankTransaction(1, 2, 10m),
            new BankTransaction(2, 1, 4m)
        };

        var chart = ChartBuilder.BuildChart(accounts, transactions);

        StringAssert.Contains(chart, $"file \"{10m} Euro\" as 1To2");
        StringAssert.Contains(chart, $"file \"{4m} Euro\" as 2To1");
    }

    /// <summary>
    /// Checks whether a run without any transaction still produces a valid chart with the components only.
    /// </summary>
    [TestMethod]
    public void BuildChartWithoutTransactionsOnlyWritesTheComponents()
    {
        var chart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), new List<BankTransaction>());

        StringAssert.Contains(chart, "component \"Start\" as Account1 {");
        Assert.IsFalse(chart.Contains("file \""), "There must be no transaction node without a transaction.");
        StringAssert.EndsWith(chart, $"@enduml{Environment.NewLine}");
    }

    /// <summary>
    /// Checks whether the amounts follow the culture of the running process, which is why the same simulation
    /// produces a different file on a German and on an English machine. The committed example was written on a
    /// German machine.
    /// </summary>
    [TestMethod]
    public void BuildChartFormatsTheAmountWithTheCurrentCulture()
    {
        var culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            var germanChart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), TestDataProvider.GetTransactions());

            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            var englishChart = ChartBuilder.BuildChart(TestDataProvider.GetAccounts(), TestDataProvider.GetTransactions());

            StringAssert.Contains(germanChart, "file \"200,00 Euro\" as 1To2");
            StringAssert.Contains(englishChart, "file \"200.00 Euro\" as 1To2");
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }
}
