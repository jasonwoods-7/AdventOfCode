namespace AoC.Y2026.Day06;

using ParsedInput = ImmutableDictionary<long, ImmutableHashSet<long>>;

public class Day06 : IAoCRunner<ParsedInput, long>
{
    public ParsedInput ParseInput(IEnumerable<string> puzzleInput) =>
        puzzleInput
            .Select(l => l.Split('-', ',').Select(long.Parse).ToImmutableArray())
            .ToDictionary(n => n.Head(), n => n.Tail().ToList())
            .Apply(d =>
            {
                var g = ParsedInput.Empty;

                foreach (var (key, values) in d)
                {
                    g = values.Aggregate(g, (current, value) =>
                        Add(Add(current, key, value), value, key)
                    );
                }

                return g;

                static ParsedInput Add(ParsedInput input, long key, long value)
                {
                    if (!input.TryGetValue(key, out var list))
                    {
                        list = ImmutableHashSet<long>.Empty;
                    }

                    return input.SetItem(key, list.Add(value));
                }
            });

    public long RunPart1(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    )
    {
        var corners = input.Choose(g => (g.Value.Count == 2, g.Key)).ToArray();

        foreach (var key in input.Keys)
        {
            var distances = corners
                .Select(c =>
                    SuperEnumerable.GetShortestPathCost<long, long>(
                        c,
                        (current, cost) => input[current].Select(n => (n, cost + 1L)),
                        key
                    )
                )
                .ToHashSet();

            if (distances.Count == 1)
            {
                return key;
            }
        }

        throw new UnreachableException();
    }

    public long RunPart2(
        ParsedInput input,
        object? state = null,
        CancellationToken cancellationToken = default
    ) => throw new NotImplementedException();
}
