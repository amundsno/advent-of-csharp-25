using AdventOfCode.Commands;
using AdventOfCode.Infrastructure;

ICommand[] commands = { new SolveCommand() };

var context = new CommandContext(Console.Out, Console.Error);

var dispatch = new CommandDispatcher(commands, context);

dispatch.Run(args);
