namespace AdventOfCode.Infrastructure;

public static class InputLoader
{
    public static IEnumerable<(string filename, string content)> GetInputs(int day)
    {
        var buildPath = AppDomain.CurrentDomain.BaseDirectory;
        var inputDirectory = $"Solutions/Day{day:00}/Inputs";
        var inputPath = Path.Combine(buildPath, "../../..", inputDirectory);

        if (!Path.Exists(inputPath))
            throw new IOException($"The directory '{inputDirectory}' does not exist");

        var files = Directory.GetFiles(inputPath, "*.in");
        if (files.Length == 0)
            throw new IOException($"No input files (*.in) in '{inputDirectory}'");

        return files.Select(file =>
        {
            var filename = Path.GetFileName(file);
            var content = File.ReadAllText(file);
            return (filename, content);
        });
    }
}