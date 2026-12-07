using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day07Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("10185,13797", new Day07().Part1(PuzzleProvider.Example(2026, 7)).ToString());
}
