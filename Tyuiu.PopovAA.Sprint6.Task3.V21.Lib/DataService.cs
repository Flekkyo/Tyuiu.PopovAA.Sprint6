using System.Numerics;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PopovAA.Sprint6.Task3.V21.Lib
{
    public class DataService : ISprint6Task3V21
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[] matrix0 = new int[matrix.GetLength(0)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                matrix0[i] = matrix[i, 0];
            }

            Array.Sort(matrix0);

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                matrix[i, 0] = matrix0[i];
            }

            return matrix;
        }
    }
}
