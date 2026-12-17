using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BabenkoIV.Sprint6.Task5.V5.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task5.V5.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[] { "0.96", "2", "4", "2.5", "-6", "7", "8.0" });

            double[] res = ds.LoadFromDataFile(tempFile);
            File.Delete(tempFile);

            // Должны остаться: 2, 4, -6, 8.0
            Assert.AreEqual(4, res.Length);
            Assert.AreEqual(2, res[0]);
            Assert.AreEqual(4, res[1]);
            Assert.AreEqual(-6, res[2]);
            Assert.AreEqual(8, res[3]);
        }
    }
}