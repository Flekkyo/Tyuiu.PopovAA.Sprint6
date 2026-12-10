using Tyuiu.PopovAA.Sprint6.Task3.V21.Lib;
namespace Tyuiu.PopovAA.Sprint6.Task3.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int[,] matrix = { { 4, 2, 1 }, { 3, 2, 5 } };
            matrix = ds.Calculate(matrix);
            int[,] wait = { { 3, 2, 1 }, { 4, 2, 5 } };
            CollectionAssert.AreEqual(wait, matrix);
        }
    }
}
