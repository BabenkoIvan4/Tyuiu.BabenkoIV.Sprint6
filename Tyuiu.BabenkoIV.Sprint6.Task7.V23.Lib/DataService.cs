using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task7.V23.Lib
{
    public class DataService : ISprint6Task7V23
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            if (lines.Length == 0)
                return new int[0, 0];

            string[] firstRow = lines[0].Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            int rows = lines.Length;
            int cols = firstRow.Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j].Trim());
                }
            }

            // В последнем столбце значения < 2 меняем на 2
            int lastCol = cols - 1;
            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, lastCol] < 2)
                {
                    matrix[i, lastCol] = 2;
                }
            }

            return matrix;
        }
    }
}