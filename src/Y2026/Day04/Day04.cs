using ParsedInput = System.Collections.Immutable.ImmutableArray<string>;

namespace AoC.Y2026.Day04;

public class Day04 : IAoCRunner<ParsedInput, long>
{
    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) => [.. puzzleInput];

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => input.Sum(Solve);

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => Solve(string.Concat(input));

    static long Solve(string barcode) =>
        Enumerable.Range(1, barcode.Length).First(count => TryBarcode(barcode, count));

    static bool TryBarcode(string barcode, int count)
    {
        var attempt = Enumerable.Repeat('?', count).ToArray();

        for (var counter = 0; counter < barcode.Length; counter++)
        {
            var current = barcode[counter];
            var expected = attempt[counter % count];

            if (current == '?')
            {
                continue;
            }

            if (expected == '?')
            {
                attempt[counter % count] = current;
            }
            else if (expected != current)
            {
                return false;
            }
        }

        return true;
    }
}
