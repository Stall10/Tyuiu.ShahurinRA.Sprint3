using Tyuiu.ShahurinRA.Sprint3.Task3.V30.Lib;
namespace Tyuiu.ShahurinRA.Sprint3.Task3.V30.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void GetMaxCharCount_ReturnsLongestAdjacentRun()
    {
        const string text = "fyyklbtyn ygrc vfyyyyh";
        Assert.AreEqual(4, new DataService().GetMaxCharCount(text, 'y'));
    }
}
