namespace AoC.Y2026.Day05.Operations;

class DivideOperation(long value) : IOperation
{
    public NumberOperation Apply(NumberOperation input) =>
        new(Math.DivRem(input.Value, value, out _));
}
