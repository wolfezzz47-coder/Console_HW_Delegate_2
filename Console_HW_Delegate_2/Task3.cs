using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Console_HW_Delegate_2;

internal class Task3
{

    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(">>> Hello, World! Лямбда-вираз");
        Console.WriteLine();

        // Лямбда-вираз приймає масив чисел та дільник, повертає кількість кратних елементів
        Func<int[], int, int> countMultiples = (array, divisor) =>
            divisor == 0 ? 0 : array.Count(x => x % divisor == 0);

        // Тестовий масив
        int[] numbers = { 7, 14, 21, 5, 10, 28, 33, 42, 0, -14 };

        Console.WriteLine($"Масив: [{string.Join(", ", numbers)}]\n");

        // Тестування з числом 7
        int result7 = countMultiples(numbers, 7);
        Console.WriteLine($"Кількість чисел, кратних 7: {result7}");

        // Тестування з іншими значеннями
        int result5 = countMultiples(numbers, 5);
        Console.WriteLine($"Кількість чисел, кратних 5: {result5}");

        int result3 = countMultiples(numbers, 3);
        Console.WriteLine($"Кількість чисел, кратних 3: {result3}");

        int result0 = countMultiples(numbers, 0);
        Console.WriteLine($"Кількість чисел, кратних 0 (захист від ділення на нуль): {result0}");
    }

}
