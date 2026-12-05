namespace AoC.Y2026.Day05.Operations;

static class OperationFactory
{
    public static IOperation Create(string operation) =>
        operation switch
        {
            "bksp" => new BackspaceOperation(),
            "oct" => new OctalOperation(),
            _ when operation.StartsWith('*', StringComparison.Ordinal) => new MultiplyOperation(
                long.Parse(operation[1..], CultureInfo.InvariantCulture)
            ),
            _ when operation.StartsWith('/', StringComparison.Ordinal) => new DivideOperation(
                long.Parse(operation[1..], CultureInfo.InvariantCulture)
            ),
            _ when operation.Split("->") is [var from, var to] => new TransformOperation(from, to),
            _ => new NumberOperation(long.Parse(operation, CultureInfo.InvariantCulture)),
        };
}
