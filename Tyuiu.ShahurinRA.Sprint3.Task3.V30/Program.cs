using Tyuiu.ShahurinRA.Sprint3.Task3.V30.Lib;
namespace Tyuiu.ShahurinRA.Sprint3.Task3.V30;
internal class Program
{
    private static void Main()
    {
        Console.Title = "Спринт #3 | Выполнил: Шахурин Р. А. | ИБКСб-26-1";
        Console.WriteLine("***************************************************************************");
        Console.WriteLine("* Спринт #3 | Алгоритмы циклической структуры | Задание #3.3 | Вариант 30 *");
        Console.WriteLine("* Выполнил: Шахурин Роман Алексеевич | ИБКСб-26-1                         *");
        Console.WriteLine("***************************************************************************");
        const string text = "fyyklbtyn ygrc vfyyyyh";
        Console.WriteLine("* Максимальное количество соседних букв y в строке:                      *");
        Console.WriteLine("* " + text.PadRight(71) + "*");
        Console.WriteLine("***************************************************************************");
        int result = new DataService().GetMaxCharCount(text, 'y');
        Console.WriteLine("* РЕЗУЛЬТАТ: " + result);
    }
}
