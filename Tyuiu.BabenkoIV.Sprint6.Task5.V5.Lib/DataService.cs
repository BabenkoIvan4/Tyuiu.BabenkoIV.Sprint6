using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task5.V5.Lib
{
    public class DataService : ISprint6Task5V5
    {
        public double[] LoadFromDataFile(string path)
        {
            List<double> results = new List<double>();

            // Читаем весь текст и разбиваем по пробелам/переносам/разделителям
            string content = File.ReadAllText(path);
            string[] tokens = content.Split(new[] { ' ', '\r', '\n', '\t', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                string normalized = token.Trim().Replace(',', '.');

                if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                {
                    // Проверка: число кратно 2
                    if (value % 2 == 0)
                    {
                        results.Add(Math.Round(value, 3));
                    }
                }
            }

            return results.ToArray();
        }
    }
}