using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day01Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("186276", new Day01().Part1(PuzzleProvider.Example(2026, 1)).ToString());

    [Fact]
    public void Part2_Example() =>
        Assert.Equal("193050", new Day01().Part2(PuzzleProvider.Example(2026, 1)).ToString());
}
