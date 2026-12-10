using System;
using System.Collections.Generic;
using System.Text;

namespace Console_HW_Delegate_2;

internal class Task6
{
    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine(">>> Hello, World! Лямбда-вираз");
        Console.WriteLine();

        string text = "Кіт спить. Кіт їсть. Пес гавкає. Кіт грається з клубком.";

        // ---------- ЛЯМБДА: слово → (знайдено?, скільки разів) ----------
        // розбиваємо текст на слова за пробілами/розділовими знаками
        Func<string, (bool found, int count)> searchWord = word =>
        {
            var words = text
                .Split(new[] { ' ', '.', ',', '!', '?', ';', ':', '\n', '\r', '\t' },
                       StringSplitOptions.RemoveEmptyEntries);

            int count = words.Count(w =>
                string.Equals(w, word, StringComparison.OrdinalIgnoreCase));

            return (count > 0, count);
        };

        // ---------- Тестування ----------
        Console.WriteLine("Текст: " + text);
        Console.WriteLine();

        string[] testWords = { "кіт", "Кіт", "пес", "собака", "клубок", "КІТ" };

        foreach (string word in testWords)
        {
            var (found, count) = searchWord(word);
            Console.ForegroundColor = found ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"\"{word}\": " +
                (found ? $"знайдено {count} раз(ів)" : "не знайдено"));
            Console.ResetColor();
        }

        Console.WriteLine();
        Console.Write("Введіть слово для пошуку: ");
        string input = Console.ReadLine() ?? "";

        var (f, c) = searchWord(input);
        Console.WriteLine(f
            ? $"Слово \"{input}\" зустрічається {c} раз(ів)."
            : $"Слово \"{input}\" не знайдено.");
    }
}
