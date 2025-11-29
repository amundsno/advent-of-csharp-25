namespace AdventOfCode.Commands.Parsing;

public static class DayArgument
{
    private const int MinDay = 1;
    private const int MaxDay = 25;

    public static (bool success, int value, string? error) Parse(string argument)
    {
        var (success, value, error) = IntArgument.Parse(argument);
        if (!success)
            return (success, value, error);

        if (value is < MinDay or > MaxDay)
            return (false, -1, $"Day '{value}' is not a valid day");

        return (true, value, null);
    }
}