namespace AdventOfCode.Commands.Parsing;

public class PartArgument
{
    public static (bool success, int value, string? error) Parse(string argument)
    {
        var (success, value, error) = IntArgument.Parse(argument);
        if (!success)
            return (success, value, error);

        if (value is not 1 and not 2)
            return (false, -1, $"Part '{value}' is not a valid part");

        return (true, value, null);
    }
}