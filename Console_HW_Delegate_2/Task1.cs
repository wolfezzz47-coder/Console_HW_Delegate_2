using System;
using System.Collections.Generic;
using System.Text;

namespace Console_HW_Delegate_2;

public class Task1
{
    // делегат, що приймає назву кольору і повертає
    // RGB-значення кольору
    delegate (int R, int G, int B) RGBLookup(string colorName);

    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(">>> Hello, World! Анонімний метод — RGB веселки.");
        Console.WriteLine();

        // анонімний метод, що реалізує делегат
        RGBLookup getRgb = delegate (string colorName)
        {
            switch (colorName.ToLower().Trim())
            {
                case "червоний":
                case "red": return (255, 0, 0);
                case "оранжевий":
                case "orange": return (255, 127, 0);
                case "жовтий":
                case "yellow": return (255, 255, 0);
                case "зелений":
                case "green": return (0, 255, 0);
                case "блакитний":
                case "blue": return (0, 0, 255);
                case "синій":
                case "indigo": return (75, 0, 130);
                case "фіолетовий":
                case "violet": return (148, 0, 211);
                default: return (-1, -1, -1);// невідомий колір
            }
        };       
        
        //передача через параметр методу, що приймає делегат
        Console.WriteLine();
        Console.Write("Введіть колір веселки: ");
        string input = Console.ReadLine() ?? "";
        var rgb = getRgb(input);
        Console.WriteLine(rgb.R < 0 ? "Не " +
            "знайдено" : $"RGB = {rgb}");
    }
}
