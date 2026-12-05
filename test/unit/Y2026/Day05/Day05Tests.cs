namespace AoC.Tests.Y2026.Day05;

[SuppressMessage("ReSharper", "AsyncApostle.AsyncMethodNamingHighlighting")]
[SuppressMessage("ReSharper", "AsyncApostle.ConfigureAwaitHighlighting")]
public class Day05Tests : AoCRunnerTests<AoC.Y2026.Day05.Day05>
{
    [Fact]
    public void Part1Example()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(["[9] [*9] [/2] [1->9] [oct] [bksp]"]);

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart1(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(4_268L);
    }

    public override async Task Part1()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            await InputHelpers.ReadInputFileAsync().ConfigureAwait(false)
        );

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart1(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(25_836L);
    }

    [Fact]
    public void Part2Example()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(["[9] [*9] [/2] [1->9] [oct] [bksp]"]);

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart2(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(35_332_647L);
    }

    public override async Task Part2()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            await InputHelpers.ReadInputFileAsync().ConfigureAwait(false)
        );

        using var cts = TokenSourceHelpers.CreateDefaultTokenSource();

        // Act
        var actual = runner.RunPart2(input, cancellationToken: cts.Token);

        // Assert
        actual.ShouldBe(38_417_765L);
    }
}
