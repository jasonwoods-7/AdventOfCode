namespace AoC.Y2026.Day05.Operations;

class MultiplyOperation(long value) : IOperation
{
    public NumberOperation Apply(NumberOperation input)
    {
        var nextValue = input.Value * value;
        return nextValue > 9_999L ? input : new NumberOperation(nextValue);
    }
}
