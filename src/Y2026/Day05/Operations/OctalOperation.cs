namespace AoC.Y2026.Day05.Operations;

class OctalOperation : IOperation
{
    public NumberOperation Apply(NumberOperation input)
    {
        var value = int.Parse(Convert.ToString(input.Value, 8), CultureInfo.InvariantCulture);
        return value > 9_999 ? input : new NumberOperation(value);
    }
}
