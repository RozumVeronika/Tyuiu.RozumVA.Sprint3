using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.RozumVA.Sprint3.Task2.V20.Lib
{
    public class DataService : ISprint3Task2V20
    {
        public double GetMultiplySeries(int value, int startValue, int stopValue)
        {
            double multSeries = 1;
            int k = startValue;

            do
            {
                multSeries *= Math.Pow(2.0 / (Math.Cos(value) + 0.5), k);
                k++;
            } while (k <= stopValue);

            return Math.Round(multSeries, 3);
        }
    }
}