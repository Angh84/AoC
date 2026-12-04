using AdventOfCode.Days.Y2026;

namespace AdventOfCode.Tests.Y2026;

public class Day03Tests
{
    [Theory]
    [InlineData("""
        #...#
        .....
        .....
        .....
        #...#
        """, "1")]
    [InlineData("""
        .#..#
        .....
        .....
        .#..#
        .....
        """, "1")]
    [InlineData("""
        .....
        .....
        .##..
        .##..
        .....
        """, "1")]
    [InlineData("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, "1")]
    [InlineData("""
        #..#
        .##.
        .##.
        #..#
        """, "2")]
    [InlineData("""
        #...#
        .....
        ..#.#
        .....
        #.#.#
        """, "2")]
    [InlineData("""
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """, "2")]
    [InlineData("""
        .##..
        .##.#
        .....
        #.##.
        ..##.
        """, "2")]
    [InlineData("""
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """, "5")]
    [InlineData("""
        #####
        #####
        #####
        #####
        #####
        """, "30")]
    public void Part1_Examples(string map, string expected) =>
        Assert.Equal(expected, new Day03().Part1(map).ToString());

    [Theory]
    [InlineData("""
        #...#
        .....
        .....
        .....
        #...#
        """, "1")]
    [InlineData("""
        .#...
        ....#
        .....
        #....
        ...#.
        """, "1")]
    [InlineData("""
        ..#..
        .....
        #...#
        .....
        ..#..
        """, "1")]
    [InlineData("""
        ....#..
        .......
        #......
        .......
        ......#
        .......
        ..#....
        """, "1")]
    [InlineData("""
        #..#..#
        .......
        .......
        #..#..#
        .......
        .......
        #..#..#
        """, "6")]
    [InlineData("""
        ..#....
        ....#..
        .#....#
        ...#...
        #....#.
        ..#....
        ....#..
        """, "6")]
    [InlineData("""
        #.###
        .##.#
        ##.##
        .#.#.
        .##.#
        """, "5")]
    [InlineData("""
        #######
        #######
        #######
        #######
        #######
        #######
        #######
        """, "196")]
    public void Part2_Examples(string map, string expected) =>
        Assert.Equal(expected, new Day03().Part2(map).ToString());
}
