using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShahurinRA.Sprint3.Task6.V17.Lib;

public class DataService : ISprint3Task6V17
{
    public int GetSumTheDivisors(int startValue, int stopValue)
    {
        int divisorCount = 0;
        for (int number = startValue; number <= stopValue; number++)
        {
            for (int divisor = 1; divisor <= number; divisor++)
            {
                if (number % divisor == 0)
                    divisorCount++;
            }
        }
        return divisorCount;
    }
}
