namespace AoC.Y2026.Day05.Operations;

[DebuggerDisplay("{Value}")]
public class NumberOperation(long value) : IOperation
{
    public static readonly NumberOperation Zero = new(0L);

    public long Value { get; } = value;

    public NumberOperation Apply(NumberOperation input) =>
        input.Value >= 1_000L ? input : new NumberOperation((input.Value * 10L) + Value);
}
