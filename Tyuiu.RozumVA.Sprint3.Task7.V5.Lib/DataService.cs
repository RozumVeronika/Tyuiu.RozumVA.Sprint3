using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.RozumVA.Sprint3.Task7.V5.Lib
{
    public class DataService : ISprint3Task7V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3.0 * x + 1.2;
                double y;

                if (Math.Abs(denominator) < 1e-9)
                {
                    y = 0;
                }
                else
                {
                    y = (2.0 * Math.Sin(x)) / denominator + Math.Cos(x) - 7.0 * x * 2.0;
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}