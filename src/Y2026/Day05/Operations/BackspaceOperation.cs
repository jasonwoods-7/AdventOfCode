namespace AoC.Y2026.Day05.Operations;

class BackspaceOperation : IOperation
{
    public NumberOperation Apply(NumberOperation input) => new(Math.DivRem(input.Value, 10, out _));
}
