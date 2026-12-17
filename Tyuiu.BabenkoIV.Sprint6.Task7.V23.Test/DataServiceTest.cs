using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.BabenkoIV.Sprint6.Task7.V23.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task7.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string tempFile = Path.GetTempFileName();
            File.WriteAllLines(tempFile, new[]
            {
                "1;5;0;3",
                "-2;4;1;0",
                "7;8;9;-5"
            });

            int[,] res = ds.GetMatrix(tempFile);
            File.Delete(tempFile);

            Assert.AreEqual(3, res.GetLength(0));
            Assert.AreEqual(4, res.GetLength(1));

            // Проверяем последний столбец: 3 (не <2), 0 -> 2, -5 -> 2
            Assert.AreEqual(3, res[0, 3]);
            Assert.AreEqual(2, res[1, 3]);
            Assert.AreEqual(2, res[2, 3]);
        }
    }
}