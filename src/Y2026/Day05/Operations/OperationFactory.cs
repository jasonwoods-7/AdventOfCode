namespace AoC.Y2026.Day05.Operations;

static class OperationFactory
{
    public static IOperation Create(string operation)
    {
        if (string.Equals(operation, "bksp", StringComparison.Ordinal))
        {
            return new BackspaceOperation();
        }

        if (string.Equals(operation, "oct", StringComparison.Ordinal))
        {
            return new OctalOperation();
        }

        if (operation[0] == '*')
        {
            var value = int.Parse(operation[1..], CultureInfo.InvariantCulture);
            return new MultiplyOperation(value);
        }

        if (operation[0] == '/')
        {
            var value = int.Parse(operation[1..], CultureInfo.InvariantCulture);
            return new DivideOperation(value);
        }

        if (operation.Contains("->", StringComparison.Ordinal))
        {
            var parts = operation.Split("->");
            var from = int.Parse(parts[0], CultureInfo.InvariantCulture);
            var to = int.Parse(parts[1], CultureInfo.InvariantCulture);
            return new TransformOperation(from, to);
        }

        var number = int.Parse(operation, CultureInfo.InvariantCulture);
        return new NumberOperation(number);
    }
}
