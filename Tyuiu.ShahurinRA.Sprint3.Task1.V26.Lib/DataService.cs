using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShahurinRA.Sprint3.Task1.V26.Lib;

public class DataService : ISprint3Task1V26
{
    public double GetSumSeries(int value, int startValue, int stopValue)
    {
        double sum = 0;
        for (int k = startValue; k <= stopValue; k++)
            sum += Math.Pow(6.0 / Math.Pow(value, k), 2);
        return Math.Round(sum, 1);
    }
}
