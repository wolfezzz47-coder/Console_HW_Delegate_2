using System;
using System.Collections.Generic;
using System.Text;

namespace Console_HW_Delegate_2;

internal class Task5
{
    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine(">>> Hello, World! Лямбда-вираз");
        Console.WriteLine();
        int[] numbers = { 5, -3, 10, -1, -3, 0, -7, 4, -1, -7 };

        // Лямбда-вираз (Func<int[], int[]>) для отримання унікальних від'ємних чисел
        Func<int[], int[]> getUniqueNegatives = arr => arr.Where(n => n < 0).Distinct().ToArray();

        // Тестування роботи
        int[] result = getUniqueNegatives(numbers);

        Console.WriteLine("Початковий масив: " + string.Join(", ", numbers));
        Console.WriteLine("Унікальні від'ємні числа: " + string.Join(", ", result));
    }
}
