using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PopovAA.Sprint6.Task2.V11.Lib
{
    public class DataService : ISprint6Task2V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == -1)
                {
                    res[x - startValue] = 0;
                }
                else
                {
                    res[x - startValue] = Math.Round(Math.Cos(x) / (x + 1) - Math.Cos(x) * 1.3 + 3 * x, 2);
                }
            }
            return res;
        }
    }
}
