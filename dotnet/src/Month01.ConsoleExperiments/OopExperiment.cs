using System;

namespace Month01.ConsoleExperiments;

public static class OopExperiment
{
    public static void Run()
    {
        Animal animal = new Dog("Rover");
        animal.Speak();
    }
}

internal abstract class Animal
{
    protected Animal(string name)
    {
        Name = name;
    }

    protected string Name { get; }

    public abstract void Speak();
}

internal sealed class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine($"{Name} says woof!");
    }
}
