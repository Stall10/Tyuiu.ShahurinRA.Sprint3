using Tyuiu.ShahurinRA.Sprint3.Task6.V17.Lib;

namespace Tyuiu.ShahurinRA.Sprint3.Task6.V17;

internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.6 | Вариант 17 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Подсчитать общее количество делителей целых чисел на отрезке [10, 20]. *");
        Console.WriteLine("***************************************************************************");
        int result = new DataService().GetSumTheDivisors(10, 20);
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result.ToString());
    }
}
