using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day05Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("4268", new Day05().Part1(PuzzleProvider.Example(2026, 5)).ToString());

    [Fact]
    public void Part2_Example() =>
        Assert.Equal("35332647", new Day05().Part2(PuzzleProvider.Example(2026, 5)).ToString());
}
