using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task4.V29.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task4.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            double wait = 0;
            for (int x = -5; x <= 5; x++)
            {
                if (x == 0) continue;
                wait += Math.Cos(x) / x;
            }
            wait = Math.Round(wait, 3);

            Assert.AreEqual(wait, ds.Calculate(-5, 5));
        }
    }
}