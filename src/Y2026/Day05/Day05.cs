using AoC.Y2026.Day05.Operations;

namespace AoC.Y2026.Day05;

using ParsedInput = ImmutableList<IOperation>;

public partial class Day05 : IAoCRunner<ParsedInput, long>
{
    [GeneratedRegex(@"\[(?<button>.*?)\]", RegexOptions.None, 1_000)]
    private static partial Regex ButtonRegex { get; }

    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        [
            .. ButtonRegex
                .Matches(puzzleInput.First())
                .Select(m => OperationFactory.Create(m.Groups["button"].Value)),
        ];

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) =>
        input
            .Cartesian(input, input)
            .Select(op =>
                op.Item3.Apply(op.Item2.Apply(op.Item1.Apply(new NumberOperation(0)))).Value
            )
            .Distinct()
            .Sum();

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    )
    {
        var seen = new System.Collections.Generic.HashSet<int>();
        PressButton(input, new NumberOperation(0), seen);
        return seen.Sum();
    }

    static void PressButton(
        ParsedInput input,
        NumberOperation current,
        System.Collections.Generic.HashSet<int> seen
    )
    {
        foreach (var next in input.Select(op => op.Apply(current)))
        {
            if (seen.Add(next.Value))
            {
                PressButton(input, next, seen);
            }
        }
    }
}
