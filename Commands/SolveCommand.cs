using System.Diagnostics;
using System.Text.RegularExpressions;
using AdventOfCode.Commands.Models;
using AdventOfCode.Commands.Parsing;
using AdventOfCode.Infrastructure;

namespace AdventOfCode.Commands;

public class SolveCommand : ICommand
{
    public string Name => "solve";
    public string Description => "Solve the puzzle for the specified day";
    private string Usage()
        => $"""
            Usage: {Name} <day> [--sample] [--part <1|2>]

            Options:
              --sample      Use samples as puzzle input
              --part <1|2>   Solve the specified part
            """;

    private record struct SolveOptions(int Day, bool UseSamples = false, int? Part = null);

    public ExitCode Execute(string[] rest, CommandContext context)
    {
        ExitCode ExitWithUsage(string? message)
        {
            context.Error.WriteLine(message);
            context.Out.WriteLine(Usage());
            return ExitCode.UserError;
        }

        var (success, options, error) = ParseOptions(rest);
        if (!success)
            return ExitWithUsage(error);

        try
        {
            var solver = SolverFactory.GetSolver(options.Day);
            var inputs = InputLoader.GetInputs(options.Day)
                .Where(input => options.UseSamples
                    ? Regex.IsMatch(input.filename, "sample")
                    : !Regex.IsMatch(input.filename, "sample"));


            foreach (var input in inputs)
            {
                Console.Out.WriteLine($"Input: {input.filename}:");
                if (options.Part is null or 1)
                    SolveAndPrint("Part 01", solver.Part01, input.content);

                if (options.Part is null or 2)
                    SolveAndPrint("Part 02", solver.Part02, input.content);

                context.Out.WriteLine();
            }

            return ExitCode.Success;
        }
        catch (Exception ex)
        {
            context.Error.WriteLine(ex);
            return ExitCode.Exception;
        }

        void SolveAndPrint(string label, Func<string, object> method, string input)
        {
            var stopwatch = Stopwatch.StartNew();
            var solution = method(input);
            var elapsed = stopwatch.Elapsed;
            context.Out.WriteLine($"  {label} ({elapsed.Milliseconds}ms): {solution} ");
        }
    }

    private (bool success, SolveOptions options, string? error) ParseOptions(string[] rest)
    {
        var options = new SolveOptions();

        if (rest.Length == 0)
            return (false, options, "No arguments provided");

        var parsedDay = DayArgument.Parse(rest[0]);
        if (!parsedDay.success)
            return (false, options, parsedDay.error);

        options.Day = parsedDay.value;

        if (rest.Length == 1)
            return (true, options, null);

        for (var i = 1; i < rest.Length; i++)
        {
            switch (rest[i])
            {
                case "--sample":
                    options.UseSamples = true;
                    break;
                case "--part":
                    if (i + 1 >= rest.Length)
                        return (false, options, "No value provided for --part");

                    var arg = rest[i + 1];
                    var parsedPart = PartArgument.Parse(arg);
                    if (!parsedPart.success)
                        return (false, options, "No value provided for --part");

                    options.Part = parsedPart.value;
                    i++;
                    break;
                default:
                    return (false, options, $"Unknown option or argument: '{rest[i]}'");
            }
        }

        return (true, options, null);
    }
}