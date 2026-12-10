using System;
using System.Collections.Generic;
using System.Text;

namespace Console_HW_Delegate_2;

internal class Task4
{
    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine(">>> Hello, World! Лямбда-вираз");
        Console.WriteLine();
        // Лямбда-вираз: приймає масив, мінімальне та максимальне значення діапазону
        Func<int[], int, int, int> countInRange = (arr, min, max) =>
            arr.Count(x => x >= min && x <= max);

        // Тестовий масив із додатними, від'ємними числами та нулем
        int[] numbers = { -15, -3, 0, 4, 8, 12, 15, 23, 42 };

        // 1. Тестування з додатними числами (діапазон від 5 до 25)
        int positiveCount = countInRange(numbers, 5, 25);
        Console.WriteLine($"Кількість чисел у діапазоні [5; 25]: {positiveCount}");

        // 2. Тестування з від'ємними числами (діапазон від -20 до -1)
        int negativeCount = countInRange(numbers, -20, -1);
        Console.WriteLine($"Кількість чисел у діапазоні [-20; -1]: {negativeCount}"); 

        // 3. Тестування змішаного діапазону (від -5 до 10)
        int mixedCount = countInRange(numbers, -5, 10);
        Console.WriteLine($"Кількість чисел у діапазоні [-5; 10]: {mixedCount}"); 

        // 4. Тестування порожнього результату (від 50 до 100)
        int emptyCount = countInRange(numbers, 50, 100);
        Console.WriteLine($"Кількість чисел у діапазоні [50; 100]: {emptyCount}"); 
    }   
}
