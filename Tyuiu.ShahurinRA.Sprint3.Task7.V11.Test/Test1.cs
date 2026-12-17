using Tyuiu.ShahurinRA.Sprint3.Task7.V11.Lib;
namespace Tyuiu.ShahurinRA.Sprint3.Task7.V11.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_MatchesFunctionFromAssignment()
    {
        double[] expected = { 20.36, 15.42, 10.99, 7.43, 4.33, 1, 0, -8.87, -13.03, -16.53, -19.60 };
        CollectionAssert.AreEqual(expected, new DataService().GetMassFunction(-5, 5));
    }
}
