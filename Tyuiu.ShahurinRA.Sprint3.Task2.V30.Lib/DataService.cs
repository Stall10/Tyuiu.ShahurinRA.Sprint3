using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShahurinRA.Sprint3.Task2.V30.Lib;

public class DataService : ISprint3Task2V30
{
    public double GetMultiplySeries(double value, int startValue, int stopValue)
    {
        double product = 1;
        int i = startValue;
        if (startValue > stopValue)
            return product + 2;

        do
        {
            product *= Math.Pow(value, 2) * i;
            i++;
        }
        while (i <= stopValue);

        return product + 2;
    }
}
