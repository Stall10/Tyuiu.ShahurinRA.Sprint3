using Tyuiu.ShahurinRA.Sprint3.Task2.V30.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task2.V30;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.2 | Вариант 30 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* P = product(i=1..11) (x^2 * i) + 2, x = 0.25");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetMultiplySeries(0.25, 1, 11);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString("G17"));
    }
}
