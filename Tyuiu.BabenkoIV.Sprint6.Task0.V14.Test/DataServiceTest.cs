using Microsoft.VisualStudio.TestTools.UnitTesting;
// Ссылка на проект .Lib (подключена в Шаге 1)
using Tyuiu.BabenkoIV.Sprint6.Task0.V14.Lib;

namespace Tyuiu.BabenkoIV.Sprint6.Task0.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int x = 2;
            // Расчет под примерную формулу при x = 2: (3*4 + 2) / (8 - 1) = 14 / 7 = 2
            double expected = 2.0;
            double actual = ds.Calculate(x);

            Assert.AreEqual(expected, actual);
        }
    }
}