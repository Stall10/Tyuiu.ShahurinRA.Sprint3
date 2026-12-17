using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShahurinRA.Sprint3.Task7.V11.Lib;

public class DataService : ISprint3Task7V11
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        var result = new double[stopValue - startValue + 1];
        for (int x = startValue; x <= stopValue; x++)
        {
            double value = 0;
            int denominator = 2 - 2 * x;
            if (denominator != 0)
                value = Math.Cos(x) + Math.Sin(x) / denominator - 4 * x;
            result[x - startValue] = Math.Round(value, 2);
        }
        return result;
    }
}

