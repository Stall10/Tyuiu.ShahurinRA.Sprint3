using Tyuiu.ShahurinRA.Sprint3.Task5.V26.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task5.V26;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.5 | Вариант 26 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* S = sum(i=1..3) sum(k=1..13) (x^k + sin(k)), x = 2");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetSumSumSeries(2, 1, 1, 3, 13);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString("G17"));
    }
}
