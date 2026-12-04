namespace AoC.Tests.Y2026.Day02;

[SuppressMessage("ReSharper", "AsyncApostle.AsyncMethodNamingHighlighting")]
[SuppressMessage("ReSharper", "AsyncApostle.ConfigureAwaitHighlighting")]
public class Day02Tests : AoCRunnerTests<AoC.Y2026.Day02.Day02>
{
    [Theory]
    [InlineData("obbvb", 16)]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    public void Part1Example(string program, long expected)
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput([program]);

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart1(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(expected);
    }

    public override async Task Part1()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(await InputHelpers.ReadInputFileAsync());

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart1(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(3_341L);
    }

    [Theory]
    [InlineData("rybryb", 32)]
    [InlineData("vrvbvg", 33)]
    [InlineData("groovyyoyo", 55)]
    [InlineData("roygbvroygbvroygbv", 103)]
    public void Part2Example(string program, long expected)
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput([program]);

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart2(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(expected);
    }

    public override async Task Part2()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(await InputHelpers.ReadInputFileAsync());

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart2(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(5_497L);
    }
}
