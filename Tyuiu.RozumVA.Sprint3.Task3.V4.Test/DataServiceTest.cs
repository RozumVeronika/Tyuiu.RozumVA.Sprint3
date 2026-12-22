using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RozumVA.Sprint3.Task3.V4.Lib;

namespace Tyuiu.RozumVA.Sprint3.Task3.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidDeleteCharInString()
        {
            DataService ds = new DataService();

            string wait = "plkdw cvkl";
            string res = ds.DeleteCharInString("plkjjdw cvjkl", 'j');

            Assert.AreEqual(wait, res);
        }
    }
}