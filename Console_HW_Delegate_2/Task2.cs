using System;
using System.Collections.Generic;
using System.Text;

namespace Console_HW_Delegate_2;

public class Task2
{
    public string Name { get; set; }
    public double Volume { get; set; }

    public Task2(string name, double volume)
    // цей конструктор створює об'єкт рюкзака з назвою та обсягом
    {
        Name = name;
        Volume = volume;
    }

    public override string ToString() 
        => $"{Name} (обсяг: {Volume} л)";

    public string Color { get; private set; }
    public string Brand { get; private set; }
    public string Fabric { get; private set; }
    public double Weight { get; private set; }
    public double MaxVolume { get; private set; }
    public static void Backpack()
    {

    }

    public static void Run()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine(">>> Hello, World! Рюкзак з " +
            "подіями та анонімними методами");
    }
}
