using AdventOfCode.Commands.Models;

namespace AdventOfCode.Commands;

public interface ICommand
{
    string Name { get; }
    string Description { get; }
    ExitCode Execute(string[] rest, CommandContext context);
}

