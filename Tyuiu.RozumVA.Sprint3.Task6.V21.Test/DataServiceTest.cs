using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task6.V21.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task6.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetSumTheDivisors()
        {
            DataService ds = new DataService();

            int wait = 0;
            for (int x = 19; x <= 30; x++)
            {
                for (int d = 1; d <= x; d++)
                {
                    if (x % d == 0)
                    {
                        wait += d;
                    }
                }
            }

            Assert.AreEqual(wait, ds.GetSumTheDivisors(19, 30));
        }
    }
}