using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task5.V15.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumSumSeries()
        {
            DataService ds = new DataService();

            double wait = 0;
            for (int i = 1; i <= 3; i++)
            {
                for (int k = 1; k <= 10; k++)
                {
                    wait += Math.Sin(5) + (Math.Pow(k, 2) / 2.0);
                }
            }
            wait = Math.Round(wait, 3);

            Assert.AreEqual(wait, ds.GetSumSumSeries(5, 1, 1, 3, 10));
        }
    }
}