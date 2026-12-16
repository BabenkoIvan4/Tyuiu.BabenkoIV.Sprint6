// Подключение интерфейса из вузовской DLL
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task0.V14.Lib
{
    public class DataService : ISprint6Task0V14
    {
        public double Calculate(int x)
        {
            // ВНИМАНИЕ: тут формула для примера.
            // Замени на свою формулу 14 варианта, если она другая!
            double result = (3 * Math.Pow(x, 2) + 2) / (4 * x - 1);
            return result;
        }
    }
}