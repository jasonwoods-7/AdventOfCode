using ParsedInput = System.Collections.Generic.IReadOnlyDictionary<long, long>;

namespace AoC.Y2026.Day01;

public class Day01 : IAoCRunner<ParsedInput, long>
{
    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        puzzleInput
            .Select(long.Parse)
            .GroupBy(i => i)
            .ToDictionary(g => g.Key, g => (long)g.Count());

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => Solve(input, OrderByDirection.Descending);

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => Solve(input, OrderByDirection.Ascending);

    static long Solve(ParsedInput input, OrderByDirection orderByDirection) =>
        input.OrderBy(kvp => kvp.Value, orderByDirection).Select(kvp => kvp.Key).Take(3).Product();
}
