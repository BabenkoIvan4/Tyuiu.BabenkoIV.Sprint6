using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BabenkoIV.Sprint6.Task1.V5.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task1.V5.Test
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

            // Длина массива: от -5 до 5 включительно с шагом 1 = 11 элементов
            Assert.AreEqual(11, res.Length);

            // Проверка первого элемента (x = -5): 
            // sin(-5) + cos(-10)/2 - 1.5*(-5) = 0.9589 - 0.4195 + 7.5 = 8.04
            Assert.AreEqual(8.04, res[0]);

            // Проверка последнего элемента (x = 5):
            // sin(5) + cos(10)/2 - 1.5*5 = -0.9589 - 0.4195 - 7.5 = -8.88
            Assert.AreEqual(-8.88, res[10]);
        }
    }
}