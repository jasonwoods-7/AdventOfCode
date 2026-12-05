namespace AoC.Y2026.Day05.Operations;

class MultiplyOperation(int value) : IOperation
{
    public NumberOperation Apply(NumberOperation input)
    {
        var nextValue = input.Value * value;
        return nextValue > 9_999 ? input : new NumberOperation(nextValue);
    }
}
