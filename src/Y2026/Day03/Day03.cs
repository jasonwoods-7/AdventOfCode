using ParsedInput = System.Collections.Immutable.ImmutableHashSet<AoC.Types.Coord>;

namespace AoC.Y2026.Day03;

public class Day03 : IAoCRunner<ParsedInput, long>
{
    delegate long SquareCounter(ParsedInput input, long x, long y, long size);

    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        [
            .. puzzleInput
                .Index()
                .SelectMany(static y => y.Item.Index(), static (y, x) => (x, y))
                .Choose(static xy => (xy.x.Item == '#', new Coord(xy.x.Index, xy.y.Index))),
        ];

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) =>
        Solve(
            input,
            static (input, x, y, size) => HasSquare(input, x, y, size, 0L) ? 1L : 0L,
            cancellationToken
        );

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) =>
        Solve(
            input,
            static (input, x, y, size) =>
                Enumerable
                    .Range(0, (int)size)
                    .Sum(rotation => HasSquare(input, x, y, size, rotation) ? 1L : 0L),
            cancellationToken
        );

    static long Solve(
        ParsedInput input,
        SquareCounter squareCounter,
        CancellationToken cancellationToken
    )
    {
        var maxX = input.Max(c => c.X);
        var maxY = input.Max(c => c.Y);
        var squareSize = Math.Min(maxX, maxY);
        var squareCount = 0L;

        for (var y = 0L; y <= maxY; y++)
        {
            for (var x = 0L; x <= maxX; x++)
            {
                for (var size = 1L; size <= squareSize - x; size++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    squareCount += squareCounter(input, x, y, size);
                }
            }
        }

        return squareCount;
    }

    static bool HasSquare(ParsedInput input, long x, long y, long size, long rotation) =>
        new[]
        {
            new Coord(x + rotation, y), // Top-left
            new Coord(x + size, y + rotation), // Top-right
            new Coord(x + size - rotation, y + size), // Bottom-right
            new Coord(x, y + size - rotation), // Bottom-left
        }.All(input.Contains);
}
