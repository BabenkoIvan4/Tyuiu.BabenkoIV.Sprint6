using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task3.V23.Lib
{
    public class DataService : ISprint6Task3V23
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int[,] result = (int[,])matrix.Clone();

            // Извлекаем значения второго столбца (индекс 1)
            int[] secondColumn = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                secondColumn[i] = result[i, 1];
            }

            // Сортируем значения второго столбца по возрастанию
            Array.Sort(secondColumn);

            // Записываем отсортированные значения обратно во второй столбец
            for (int i = 0; i < rows; i++)
            {
                result[i, 1] = secondColumn[i];
            }

            return result;
        }
    }
}