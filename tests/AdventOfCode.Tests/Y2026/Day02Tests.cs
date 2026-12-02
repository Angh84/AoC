using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day02Tests
{
    [Theory]
    [InlineData("obbvb", "16")]
    [InlineData("roygbv", "11")]
    [InlineData("vbgyor", "30")]
    [InlineData("vvvvvv", "35")]
    public void Part1_Examples(string program, string expected) =>
        Assert.Equal(expected, new Day02().Part1(program).ToString());

    [Theory]
    [InlineData("rybryb", "32")]
    [InlineData("vrvbvg", "33")]
    [InlineData("groovyyoyo", "55")]
    [InlineData("roygbvroygbvroygbv", "103")]
    public void Part2_Examples(string program, string expected) =>
        Assert.Equal(expected, new Day02().Part2(program).ToString());
}
