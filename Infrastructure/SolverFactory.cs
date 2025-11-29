using AdventOfCode.Solutions;

namespace AdventOfCode.Infrastructure;

public static class SolverFactory
{
    public static ISolver GetSolver(int day)
    {
        var className = $"AdventOfCode.Solutions.Day{day:00}.Day{day:00}";

        var type = Type.GetType(className);
        if (type is null)
            throw new InvalidOperationException($"No type exist with name '{className}'");

        var instance = Activator.CreateInstance(type);
        if (instance is null)
            throw new InvalidOperationException($"Could not instantiate class with name '{className}'");

        return (ISolver)instance;
    }
}