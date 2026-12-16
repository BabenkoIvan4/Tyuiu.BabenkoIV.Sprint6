using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BabenkoIV.Sprint6.Task2.V14.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task2.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Длина массива от -5 до 5 с шагом 1 = 11
            Assert.AreEqual(11, res.Length);

            // x = -5: 5 - 3*(-5) + (1 + sin(-5)) / (2*(-5) - 0.5) = 20 + (1 - 0.9589)/(-10.5) = 20 - 0.0039 = 19.996 -> 20
            Assert.AreEqual(20.0, res[0]);

            // x = 0: 5 - 0 + (1 + 0) / (0 - 0.5) = 5 - 2 = 3
            Assert.AreEqual(3.0, res[5]);

            // x = 1: 5 - 3 + (1 + sin(1)) / 1.5 = 2 + 1.8415 / 1.5 = 3.2276 -> 3.23
            Assert.AreEqual(3.23, res[6]);

            // x = 5: 5 - 15 + (1 + sin(5)) / 9.5 = -10 + 0.0411 / 9.5 = -9.9957 -> -10
            Assert.AreEqual(-10.0, res[10]);
        }
    }
}