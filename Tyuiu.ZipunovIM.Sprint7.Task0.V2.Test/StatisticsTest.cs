using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2.Test;

[TestClass]
public class StatisticsTest
{
    [TestMethod]
    public void Calculate_ReturnsCountSumAverageMinAndMax()
    {
        Statistics result = Statistics.Calculate(new List<decimal> { 7.5m, 1.5m, 6m });

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(15m, result.Sum);
        Assert.AreEqual(5m, result.Average);
        Assert.AreEqual(1.5m, result.Min);
        Assert.AreEqual(7.5m, result.Max);
    }

    [TestMethod]
    public void Calculate_WithEmptyList_ReturnsZero()
    {
        Statistics result = Statistics.Calculate(new List<decimal>());

        Assert.AreEqual(0, result.Count);
        Assert.AreEqual(0m, result.Sum);
        Assert.AreEqual(0m, result.Average);
    }
}
