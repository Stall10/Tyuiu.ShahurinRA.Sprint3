using Tyuiu.ShahurinRA.Sprint3.Task4.V1.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task4.V1;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.4 | Вариант 1 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Sum sin(x)/x for x = -5..5; stop when x = 0");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().Calculate(-5, 5);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString("G17"));
    }
}
