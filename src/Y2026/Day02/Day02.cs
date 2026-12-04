namespace AoC.Y2026.Day02;

public class Day02 : IAoCRunner<string, long>
{
    public string ParseInput(IEnumerable<string> puzzleInput) => puzzleInput.Single();

    public long RunPart1(
        string input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => Solve(input, cancellationToken);

    public long RunPart2(
        string input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) =>
        Solve(
            new string(
                input
                    .OrderBy(c =>
                        c switch
                        {
                            'r' => 0,
                            'o' => 5,
                            'y' => 4,
                            'g' => 3,
                            'b' => 2,
                            'v' => 1,
                            _ => 6,
                        }
                    )
                    .ToArray()
            ),
            cancellationToken
        );

    static long Solve(string input, CancellationToken cancellationToken)
    {
        var map = new LinkedList<char>("roygbv".ToCharArray());

        return input.Aggregate(
            (current: map.First!, score: 0L),
            (acc, c) =>
            {
                var next = acc.current;
                if (next.Value == c)
                {
                    return (next, acc.score + 6);
                }

                while (next.Value != c)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    next = next.NextOrFirst();
                    acc.score++;
                }

                return (next, acc.score);
            },
            acc => acc.score
        );
    }
}
