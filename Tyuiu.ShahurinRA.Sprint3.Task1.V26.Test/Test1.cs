using Tyuiu.ShahurinRA.Sprint3.Task1.V26.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task1.V26.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().GetSumSeries(5, 1, 8); Assert.AreEqual(1.5, result, 1e-8);
    }
}
