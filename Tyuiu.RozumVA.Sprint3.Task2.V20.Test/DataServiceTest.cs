using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task2.V20.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task2.V20.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            double wait = 1;
            for (int k = 1; k <= 6; k++)
            {
                wait *= Math.Pow(2.0 / (Math.Cos(1) + 0.5), k);
            }
            wait = Math.Round(wait, 3);

            Assert.AreEqual(wait, ds.GetMultiplySeries(1, 1, 6));
        }
    }
}