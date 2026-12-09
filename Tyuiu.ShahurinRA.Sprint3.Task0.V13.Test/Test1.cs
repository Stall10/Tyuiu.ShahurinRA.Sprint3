using Tyuiu.ShahurinRA.Sprint3.Task0.V13.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task0.V13.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().GetSumSeries(0.5, 1, 20); Assert.AreEqual(0.2981987837906575, result, 1e-10);
    }
}
