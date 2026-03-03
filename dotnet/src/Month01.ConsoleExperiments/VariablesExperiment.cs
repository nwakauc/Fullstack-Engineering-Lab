using System;

namespace Month01.ConsoleExperiments;

public static class VariablesExperiment
{
    public static void Run()
    {
        int valueType = 42;
        object boxed = valueType; // boxing example
        Console.WriteLine($"Boxed value: {boxed}");
    }
}
