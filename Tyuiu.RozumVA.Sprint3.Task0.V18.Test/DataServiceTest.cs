using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task0.V18.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task0.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMultiplySeries()
        {
            DataService ds = new DataService();

            int value = 1;
            int startValue = 1;
            int stopValue = 6;

            double wait = Math.Round(
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 1) *
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 2) *
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 3) *
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 4) *
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 5) *
                Math.Pow(2.0 / (Math.Cos(1) + 0.5), 6),
                3
            );

            Assert.AreEqual(wait, ds.GetMultiplySeries(value, startValue, stopValue));
        }
    }
}