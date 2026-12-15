using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace d;

public interface IAnimal
{
    string Name { get; }
    string Sound { get; }
}

public class Dog: IAnimal
{
    public string Name { get; }
    public string Sound => "Гав";
    public Dog(string name)
    {
        Name = name;
    }
    public static void MakeSound(IAnimal animal)
    {
        Console.Write($"{animal.Name} говорит {animal.Sound}");
    }
}

