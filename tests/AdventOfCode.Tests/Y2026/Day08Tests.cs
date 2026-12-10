using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day08Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("dceacbed", new Day08().Part1(PuzzleProvider.Example(2026, 8)).ToString());

    [Fact]
    public void Part2_Example() =>
        Assert.Equal("edebcaac", new Day08().Part2(PuzzleProvider.Example(2026, 8)).ToString());
}
