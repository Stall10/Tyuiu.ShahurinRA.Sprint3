using Tyuiu.ShahurinRA.Sprint3.Task1.V26.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task1.V26;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.1 | Вариант 26 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* S = sum(k=1..8) (6 / n^k)^2, n = 5");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetSumSeries(5, 1, 8);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString("G17"));
    }
}
