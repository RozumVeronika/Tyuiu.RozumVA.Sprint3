using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task7.V5.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task7.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;
            int len = stopValue - startValue + 1;

            double[] valueWaitArray = new double[len];
            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3.0 * x + 1.2;
                double y = Math.Abs(denominator) < 1e-9
                    ? 0
                    : (2.0 * Math.Sin(x)) / denominator + Math.Cos(x) - 7.0 * x * 2.0;

                valueWaitArray[index++] = Math.Round(y, 2);
            }

            double[] res = ds.GetMassFunction(startValue, stopValue);
            CollectionAssert.AreEqual(valueWaitArray, res);
        }
    }
}