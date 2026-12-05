namespace AoC.Y2026.Day05.Operations;

class OctalOperation : IOperation
{
    public NumberOperation Apply(NumberOperation input)
    {
        var value = long.Parse(Convert.ToString(input.Value, 8), CultureInfo.InvariantCulture);
        return value > 9_999L ? input : new NumberOperation(value);
    }
}
