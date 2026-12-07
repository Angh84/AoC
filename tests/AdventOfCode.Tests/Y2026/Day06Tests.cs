using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day06Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("6", new Day06().Part1(PuzzleProvider.Example(2026, 6)).ToString());

    // The example places lights 1, 2 and 3 at its own coordinates and asks for light 7,
    // so it goes through Locate rather than Part2.
    [Fact]
    public void Part2_Example() =>
        Assert.Equal(new Vect(12, 22), Day06.Locate(
            PuzzleProvider.Example(2026, 6),
            new(11, 20), new(10, 22), new(12, 20),
            7));
}
