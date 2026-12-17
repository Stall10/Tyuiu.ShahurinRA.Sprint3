using Tyuiu.ShahurinRA.Sprint3.Task6.V17.Lib;
namespace Tyuiu.ShahurinRA.Sprint3.Task6.V17.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void GetSumTheDivisors_CountsDivisorsFromTenThroughTwenty()
    {
        Assert.AreEqual(43, new DataService().GetSumTheDivisors(10, 20));
    }
}
