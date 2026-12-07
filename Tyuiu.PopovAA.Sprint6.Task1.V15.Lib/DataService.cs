using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.PopovAA.Sprint6.Task1.V15.Lib
{
    public class DataService : ISprint6Task1V15
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[stopValue - startValue + 1];
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x - 0.7 == 0)
                {
                    res[x - startValue] = 0;
                }
                else
                {
                    res[x - startValue] = Math.Round(Math.Cos(x) / (x - 0.7) - Math.Sin(x) * 12 * x + 2, 2);
                }
            }
            return res;
        }
    }
}
