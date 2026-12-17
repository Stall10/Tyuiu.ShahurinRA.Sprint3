using Tyuiu.ShahurinRA.Sprint3.Task2.V30.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task2.V30.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().GetMultiplySeries(0.25, 1, 11); Assert.AreEqual(13051.34, result, 1e-12);
    }
}

