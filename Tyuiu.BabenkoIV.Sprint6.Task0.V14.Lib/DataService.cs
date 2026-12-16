// Подключение интерфейса из вузовской DLL
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task0.V14.Lib
{
    public class DataService : ISprint6Task0V14
    {
        public double Calculate(int x)
        {
            double result = Math.Pow(1 - x, 2) / (-3 * x);
            return Math.Round(result, 3);
        }
    }
}