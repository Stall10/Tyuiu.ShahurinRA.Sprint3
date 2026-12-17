using Tyuiu.ShahurinRA.Sprint3.Task7.V11.Lib;
using System.Globalization;

namespace Tyuiu.ShahurinRA.Sprint3.Task7.V11;

internal class Program
{
    private static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.7 | Вариант 11 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* F(x)=cos(x)+sin(x)/(2-2*x)-4x, x=-5..5; division by zero returns 0; round to 2 decimals");
        Console.WriteLine("***************************************************************************\n");
        var result = new DataService().GetMassFunction(-5, 5);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + string.Join(", ", result.Select(value => value.ToString("F2", CultureInfo.InvariantCulture))));
    }
}


