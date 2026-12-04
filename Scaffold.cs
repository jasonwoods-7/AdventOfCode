#pragma warning disable MA0048 // File-based apps intentionally use their own name.

using System.Globalization;

const string sourceTemplate = """
using ParsedInput = long;

namespace AoC.Y2026.Day04;

public class Day04 : IAoCRunner<ParsedInput, long>
{
    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        throw new NotImplementedException();

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => throw new NotImplementedException();

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => throw new NotImplementedException();
}
""";

const string testTemplate = """
namespace AoC.Tests.Y2026.Day04;

[SuppressMessage("ReSharper", "AsyncApostle.AsyncMethodNamingHighlighting")]
[SuppressMessage("ReSharper", "AsyncApostle.ConfigureAwaitHighlighting")]
public class Day04Tests : AoCRunnerTests<AoC.Y2026.Day04.Day04>
{
    public override async Task Part1()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            await InputHelpers.ReadInputFileAsync().ConfigureAwait(false)
        );

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart1(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(0);
    }

    public override async Task Part2()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            await InputHelpers.ReadInputFileAsync().ConfigureAwait(false)
        );

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart2(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(0);
    }
}
""";

var today = DateTime.Today;
if (args.Length > 2)
{
    Console.Error.WriteLine("Usage: dotnet run Scaffold.cs [year] [day]");
    return 1;
}

if (
    args.Length > 0
    && !int.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out _)
)
{
    Console.Error.WriteLine($"Invalid year: {args[0]}");
    return 1;
}

if (
    args.Length > 1
    && !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out _)
)
{
    Console.Error.WriteLine($"Invalid day: {args[1]}");
    return 1;
}

var year =
    args.Length > 0
        ? int.Parse(args[0], NumberStyles.None, CultureInfo.InvariantCulture)
        : today.Year;
var day =
    args.Length > 1
        ? int.Parse(args[1], NumberStyles.None, CultureInfo.InvariantCulture)
        : today.Day;

if (year is < 2015 or > 9999)
{
    Console.Error.WriteLine("Year must be between 2015 and 9999.");
    return 1;
}

if (day is < 1 or > 25)
{
    Console.Error.WriteLine("Day must be between 1 and 25.");
    return 1;
}

var repositoryRoot = FindRepositoryRoot(Directory.GetCurrentDirectory());
if (repositoryRoot is null)
{
    Console.Error.WriteLine("Could not find the repository root.");
    return 1;
}

var yearName = $"Y{year.ToString(CultureInfo.InvariantCulture)}";
var dayName = $"Day{day.ToString("D2", CultureInfo.InvariantCulture)}";
var sourcePath = Path.Combine(repositoryRoot, "src", yearName, dayName, $"{dayName}.cs");
var testPath = Path.Combine(
    repositoryRoot,
    "test",
    "unit",
    yearName,
    dayName,
    $"{dayName}Tests.cs"
);
var existingFiles = new[] { sourcePath, testPath }.Where(File.Exists).ToArray();
if (existingFiles.Length > 0)
{
    Console.Error.WriteLine("Refusing to overwrite existing file(s):");
    foreach (var existingFile in existingFiles)
    {
        Console.Error.WriteLine($"  {Path.GetRelativePath(repositoryRoot, existingFile)}");
    }

    return 1;
}

Directory.CreateDirectory(Path.GetDirectoryName(sourcePath)!);
Directory.CreateDirectory(Path.GetDirectoryName(testPath)!);
File.WriteAllText(
    sourcePath,
    ReplaceTemplateNames(sourceTemplate, yearName, dayName) + Environment.NewLine
);
File.WriteAllText(
    testPath,
    ReplaceTemplateNames(testTemplate, yearName, dayName) + Environment.NewLine
);

Console.WriteLine($"Created {Path.GetRelativePath(repositoryRoot, sourcePath)}");
Console.WriteLine($"Created {Path.GetRelativePath(repositoryRoot, testPath)}");
return 0;

static string? FindRepositoryRoot(string startDirectory)
{
    var directory = new DirectoryInfo(startDirectory);
    while (directory is not null)
    {
        if (
            File.Exists(Path.Combine(directory.FullName, "AoC.slnx"))
            && File.Exists(Path.Combine(directory.FullName, "src", "AoC.csproj"))
        )
        {
            return directory.FullName;
        }

        directory = directory.Parent;
    }

    return null;
}

static string ReplaceTemplateNames(string template, string yearName, string dayName) =>
    template
        .Replace("Y2026", yearName, StringComparison.Ordinal)
        .Replace("Day04", dayName, StringComparison.Ordinal);
