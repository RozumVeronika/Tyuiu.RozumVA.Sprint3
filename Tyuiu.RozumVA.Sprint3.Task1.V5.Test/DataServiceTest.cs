using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task1.V5.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task1.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            double wait = 1;
            for (int k = 1; k <= 10; k++)
            {
                wait *= Math.Cos(0.1) + Math.Pow(k, -2);
            }
            wait = Math.Round(wait, 3);

            Assert.AreEqual(wait, ds.GetMultiplySeries(1, 10));
        }
    }
}