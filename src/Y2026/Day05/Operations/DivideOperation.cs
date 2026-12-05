namespace AoC.Y2026.Day05.Operations;

class DivideOperation(int value) : IOperation
{
    public NumberOperation Apply(NumberOperation input) =>
        new(Math.DivRem(input.Value, value, out _));
}
