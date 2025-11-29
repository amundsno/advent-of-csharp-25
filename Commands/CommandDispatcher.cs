using AdventOfCode.Commands.Models;

namespace AdventOfCode.Commands;

public class CommandDispatcher(ICommand[] commands, CommandContext context)
{
    public ExitCode Run(string[] args)
    {
        if (args.Length == 0)
            return ExitWithUsage("No command provided");

        var arg = args[0];
        var command = commands.SingleOrDefault(cmd => cmd.Name.Equals(arg));
        if (command is null)
            return ExitWithUsage($"Unknown command: {arg}");

        try
        {
            return command.Execute(args[1..], context);
        }
        catch (Exception ex)
        {
            context.Error.WriteLine(ex);
            return ExitCode.Exception;
        }
    }

    private ExitCode ExitWithUsage(string message)
    {
        context.Error.WriteLine(message);
        context.Out.WriteLine(Usage());
        return ExitCode.UserError;
    }

    private string Usage()
    {
        var commandLines = string.Join(
            Environment.NewLine,
            commands.Select(cmd => $"  {cmd.Name,-10}{cmd.Description}")
        );
        return $"""
                Usage: dotnet run -- <command> [arguments] [options]

                Commands:
                {commandLines}   
                """;
    }
}