using Tyuiu.ShahurinRA.Sprint3.Task5.V26.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task5.V26.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().GetSumSumSeries(2, 1, 1, 3, 13); Assert.AreEqual(49146.88437685048, result, 1e-8);
    }
}
