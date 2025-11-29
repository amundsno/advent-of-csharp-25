namespace AdventOfCode.Commands.Parsing;

public static class IntArgument
{
    public static (bool success, int value, string? error) Parse(string argument)
    {
        if (string.IsNullOrWhiteSpace(argument))
            return (false, -1, "Empty argument");
        if (!int.TryParse(argument, out var value))
            return (false, -1, $"Could not parse '{argument}' to an integer");

        return (true, value, null);
    }
}