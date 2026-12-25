using Tyuiu.PopovAA.Sprint6.Task7.V2.Lib;
using System.IO;
namespace Tyuiu.PopovAA.Sprint6.Task7.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest 
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = @"C:\Users\Артем\Downloads\InPutDataFileTask7V2.csv";

            int[,] wait = new int[,]
            {
                { -19, -8, -5, 17, 13, -6, 20, 3, 8, 3 },
                { 555, 555, 555, 11, 555, 555, -13, -13, -11, 555 },
                { -8, 20, 14, -8, -8, 10, -13, 8, -10, -15 },
                { 17, 16, -20, -16, -9, 20, -13, -15, -12, 3 },
                { -18, -16, -16, -18, 1, 8, 8, 2, -3, 1 },
                { -7, 0, -5, 4, -19, -11, -18, 20, 16, -1 },
                { 6, 7, 1, -8, -19, 17, -11, 0, 15, 18 },
                { 6, 15, 1, -5, -4, -6, 12, -11, -19, -19 },
                { 15, -10, 16, 16, 6, 0, 16, 17, -10, -10 },
                { 19, 7, 5, -9, -4, 12, 19, -20, 8, 10 }
            };

            var res = ds.GetMatrix(path);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
