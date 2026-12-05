namespace AoC.Y2026.Day05.Operations;

public class NumberOperation(int value) : IOperation
{
    public int Value { get; } = value;

    public NumberOperation Apply(NumberOperation input) =>
        input.Value >= 1_000 ? input : new NumberOperation((input.Value * 10) + Value);
}
