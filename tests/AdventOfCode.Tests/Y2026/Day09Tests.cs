using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day09Tests
{
    [Fact]
    public void Part1_Example() =>
        Assert.Equal("290521", new Day09().Part1(PuzzleProvider.Example(2026, 9)).ToString());

    [Theory]
    [InlineData("""
        F-7
        |#|
        L-J
        """, "50104")]
    [InlineData("""
        ..........
        .|.F..|...
        ..|....-..
        ...L.F-..J
        L...#...-.
        .....-...|
        ..7#L..|..
        |.........
        ..||..-.-.
        ..........
        """, "1853455")]
    public void Part1_Examples(string board, string expected) =>
        Assert.Equal(expected, new Day09().Part1(board).ToString());

    [Fact]
    public void Part2_Example() =>
        Assert.Equal("662985", new Day09().Part2(PuzzleProvider.Example(2026, 9)).ToString());

    [Fact]
    public void Part2_LargerExample() =>
        Assert.Equal("2663193", new Day09().Part2("""
            ..........
            .|.F..|...
            ..|....-..
            ...L.F-..J
            L...#...-.
            .....-...|
            ..7#L..|..
            |.........
            ..||..-.-.
            ..........
            """).ToString());
}
