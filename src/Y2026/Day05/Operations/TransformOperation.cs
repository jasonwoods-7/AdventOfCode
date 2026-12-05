namespace AoC.Y2026.Day05.Operations;

class TransformOperation(string from, string to) : IOperation
{
    public NumberOperation Apply(NumberOperation input) =>
        new(
            long.Parse(
                input
                    .Value.ToString(CultureInfo.InvariantCulture)
                    .Replace(from, to, StringComparison.Ordinal),
                CultureInfo.InvariantCulture
            )
        );
}
