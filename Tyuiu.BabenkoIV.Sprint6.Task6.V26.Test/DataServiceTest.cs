using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BabenkoIV.Sprint6.Task6.V26.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task6.V26.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllLines(tempPath, new[]
            {
                "Hello world test",
                "C# windows forms application",
                "Tyuiu sprint six"
            });

            string actual = ds.CollectTextFromFile(tempPath);
            File.Delete(tempPath);

            Assert.AreEqual("test application six", actual);
        }
    }
}