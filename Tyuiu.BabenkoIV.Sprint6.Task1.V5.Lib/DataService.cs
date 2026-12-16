using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BabenkoIV.Sprint6.Task1.V5.Lib
{
    public class DataService : ISprint6Task1V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2.0;
                double result;

                if (denominator == 0)
                {
                    result = 0;
                }
                else
                {
                    result = Math.Sin(x) + (Math.Cos(2 * x) / denominator) - 1.5 * x;
                }

                valueArray[count] = Math.Round(result, 2);
                count++;
            }

            return valueArray;
        }
    }
}