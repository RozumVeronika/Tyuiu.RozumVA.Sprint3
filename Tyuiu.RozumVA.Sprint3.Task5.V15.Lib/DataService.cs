using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.RozumVA.Sprint3.Task5.V15.Lib
{
    public class DataService : ISprint3Task5V15
    {
        public double GetSumSumSeries(int x, int startValue1, int startValue2, int stopValue1, int stopValue2)
        {
            double sumSeries = 0;

            for (int i = startValue1; i <= stopValue1; i++)
            {
                for (int k = startValue2; k <= stopValue2; k++)
                {
                    sumSeries += Math.Sin(x) + (Math.Pow(k, 2) / 2.0);
                }
            }

            return Math.Round(sumSeries, 3);
        }
    }
}