using Tyuiu.ShahurinRA.Sprint3.Task4.V1.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task4.V1.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().Calculate(-5, 5); Assert.AreEqual(0.9621742221477501, result, 1e-12);
    }
}
