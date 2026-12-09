using Tyuiu.ShahurinRA.Sprint3.Task7.V11.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task7.V11.Test;

[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
        var result = new DataService().GetMassFunction(-5, 5); CollectionAssert.AreEqual(new double[] { 20.2, 15.27, 11.03, 7.74, 4.75, 1, 0, -7.96, -12.95, -16.78, -19.84 }, result);
    }
}
