using Tyuiu.PopovAA.Sprint6.Task1.V15.Lib;
namespace Tyuiu.PopovAA.Sprint6.Task1.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int x = 1;
            int y = 1;
            double[] res = ds.GetMassFunction(x, y);
            double[] wait = { -6.3 };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
