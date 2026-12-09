using Tyuiu.ShahurinRA.Sprint3.Task0.V13.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task0.V13;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.0 | Вариант 13 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* S = sum(k=1..20) ((a^k + 1/2) * cos(k)), a = 0.5");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetSumSeries(0.5, 1, 20);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString("G17"));
    }
}
