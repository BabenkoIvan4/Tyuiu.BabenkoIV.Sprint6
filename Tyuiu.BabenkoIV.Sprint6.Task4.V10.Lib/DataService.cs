using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task4.V10.Lib
{
    public class DataService : ISprint6Task4V10
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 3;
                double result;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    result = 0;
                }
                else
                {
                    result = (5 * x + 2.5) / denominator + 2 * x + Math.Cos(x);
                }

                valueArray[count] = Math.Round(result, 2);
                count++;
            }

            return valueArray;
        }
    }
}