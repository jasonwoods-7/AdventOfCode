using ParsedInput = System.Collections.Immutable.ImmutableHashSet<AoC.Types.Coord>;

namespace AoC.Y2026.Day03;

public class Day03 : IAoCRunner<ParsedInput, long>
{
    delegate long SquareCounter(ParsedInput input, long x, long y, long size);

    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        [
            .. puzzleInput
                .Index()
                .SelectMany(y => y.Item.Index(), (y, x) => (x, y))
                .Choose(xy => (xy.x.Item == '#', new Coord(xy.x.Index, xy.y.Index))),
        ];

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) =>
        Solve(
            input,
            static (input, x, y, size) =>
            {
                var square = new[]
                {
                    new Coord(x, y),
                    new Coord(x + size, y),
                    new Coord(x, y + size),
                    new Coord(x + size, y + size),
                };

                return square.All(input.Contains) ? 1 : 0;
            },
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
            {
                var squareCount = 0L;
                for (var rotation = 0; rotation < size; rotation++)
                {
                    var square = new[]
                    {
                        // Top-left corner
                        new Coord(x + rotation, y),
                        // Top-right corner
                        new Coord(x + size, y + rotation),
                        // Bottom-right corner
                        new Coord(x + size - rotation, y + size),
                        // Bottom-left corner
                        new Coord(x, y + size - rotation),
                    };

                    if (square.All(input.Contains))
                    {
                        squareCount++;
                    }
                }

                return squareCount;
            },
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
}
