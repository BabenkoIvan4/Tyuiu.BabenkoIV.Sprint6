using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BabenkoIV.Sprint6.Task4.V10.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task4.V10.Test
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

            // x = -5: -15.4
            Assert.AreEqual(-15.4, res[0]);

            // x = 0: (2.5 / 3) + 0 + 1 = 1.83
            Assert.AreEqual(1.83, res[5]);

            // x = 5: (27.5 / (sin(5)+3)) + 10 + cos(5) = 7.915 + 10 + 0.284 = 18.2
            Assert.AreEqual(18.2, res[10]);
        }
    }
}