using AoC.Tests.Extensions;

namespace AoC.Tests.Y2026.Day03;

[SuppressMessage("ReSharper", "AsyncApostle.AsyncMethodNamingHighlighting")]
[SuppressMessage("ReSharper", "AsyncApostle.ConfigureAwaitHighlighting")]
public class Day03Tests : AoCRunnerTests<AoC.Y2026.Day03.Day03>
{
    public override async Task Part1()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(await InputHelpers.ReadInputFileAsync());

        // Act
        var actual = runner.RunPart1(input);

        // Assert
        actual.ShouldBe(415);
    }

    [Theory]
    [InlineData(
        """
        .#.
        #.#
        .#.
        """,
        1
    )]
    [InlineData(
        """
        #...#
        .....
        .....
        .....
        #...#
        """,
        1
    )]
    [InlineData(
        """
        .#...
        ....#
        .....
        #....
        ...#.
        """,
        1
    )]
    [InlineData(
        """
        ..#..
        .....
        #...#
        .....
        ..#..
        """,
        1
    )]
    [InlineData(
        """
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """,
        1
    )]
    [InlineData(
        """
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """,
        6
    )]
    [InlineData(
        """
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """,
        6
    )]
    [InlineData(
        """
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """,
        5
    )]
    [InlineData(
        """
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """,
        196
    )]
    public void Part2Example(string map, long expected)
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(map);

        // Act
        var actual = runner.RunPart2(input);

        // Assert
        actual.ShouldBe(expected);
    }

    public override async Task Part2()
    {
        // Arrange
        var runner = CreateRunner();

        var input = runner.ParseInput(await InputHelpers.ReadInputFileAsync());

        // Act
        var actual = runner.RunPart2(input);

        // Assert
        actual.ShouldBe(2_553L);
    }
}
