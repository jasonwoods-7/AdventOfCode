namespace AoC.Y2026.Day05.Operations;

class TransformOperation(int from, int to) : IOperation
{
    public NumberOperation Apply(NumberOperation input) =>
        new(
            int.Parse(
                input
                    .Value.ToString(CultureInfo.InvariantCulture)
                    .Replace(
                        from.ToString(CultureInfo.InvariantCulture),
                        to.ToString(CultureInfo.InvariantCulture),
                        StringComparison.Ordinal
                    ),
                CultureInfo.InvariantCulture
            )
        );
}
