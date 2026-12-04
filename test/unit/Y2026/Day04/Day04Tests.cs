using AoC.Tests.Extensions;

namespace AoC.Tests.Y2026.Day04;

[SuppressMessage("ReSharper", "AsyncApostle.AsyncMethodNamingHighlighting")]
[SuppressMessage("ReSharper", "AsyncApostle.ConfigureAwaitHighlighting")]
public class Day04Tests : AoCRunnerTests<AoC.Y2026.Day04.Day04>
{
    [Fact]
    public void Part1Example()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            """
            rgbrgbrgbr
            ?rv
            o??v???y
            ??bg?v??
            ??b?????
            ???
            """
        );

        // Act
        var actual = runner.RunPart1(input);

        // Assert
        actual.ShouldBe(16);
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
        actual.ShouldBe(8_144L);
    }

    [Fact]
    public void Part2Example()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(
            """
            rro??
            ?g
            ?g???
            ??r?????
            ??g?
            ??
            yy?v?o
            ???v
            b?g??
            ?y??v?or
            ????r?o
            ??
            ?????
            ?r??v?r
            """
        );

        // Act
        var actual = runner.RunPart2(input);

        // Assert
        actual.ShouldBe(16);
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
        actual.ShouldBe(1_932L);
    }
}
