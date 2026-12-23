using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;
namespace Tyuiu.PopovAA.Sprint6.Task7.V2.Lib
{
    public class DataService : ISprint6Task7V2
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            lines = Array.FindAll(lines, line => !string.IsNullOrWhiteSpace(line));

            int rowCount = lines.Length;
            int colCount = lines[0].Split(';').Length;

            int[,] matrix = new int[rowCount, colCount];

            for (int i = 0; i < rowCount; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < colCount; j++)
                {
                    matrix[i, j] = int.Parse(values[j].Trim());
                }
            }

            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            int xRow = 1;

            for (int r = xRow; r <= xRow; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (matrix[r, c] % 2 == 0)
                    {
                        matrix[r, c] = 555;
                    }
                }
            }

            return matrix;
        }
    }
}
