using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task2.V14.Lib
{
    public class DataService : ISprint6Task2V14
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 0.5;
                double result;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    result = 0;
                }
                else
                {
                    result = 5 - 3 * x + (1 + Math.Sin(x)) / denominator;
                }

                valueArray[count] = Math.Round(result, 2);
                count++;
            }

            return valueArray;
        }
    }
}