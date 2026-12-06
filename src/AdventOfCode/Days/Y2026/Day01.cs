namespace AdventOfCode.Days.Y2026;

public class Day01 : IDay
{
    public object Part1(string input)
    {
        return input.Split(Environment.NewLine)
            .Select(int.Parse)
            .CountBy(i => i)
            .OrderByDescending(kv => kv.Value).Take(3)
            .Select(i => i.Key)
            .Aggregate((acc, i) => acc * i);
    }

    public object Part2(string input)
    {
        return input.Split(Environment.NewLine)
            .Select(int.Parse)
            .CountBy(i => i)
            .OrderBy(kv => kv.Value).Take(3)
            .Select(i => i.Key)
            .Aggregate((acc, i) => acc * i);
    }
}
