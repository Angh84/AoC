using System.Text;

namespace AdventOfCode.Days.Y2026;

public class Day02 : IDay
{
    private const string WayPoints = "roygbv";
    public object Part1(string input)
    {
        var currentPos = 0;
        var distanceTraveled = 0;
        foreach (var instruction in input)
        {
            var nextPos = WayPoints.IndexOf(instruction);
            distanceTraveled += GetDistance(currentPos, nextPos);
            currentPos = nextPos;
        }
        return distanceTraveled;
    }
    private static int GetDistance(int currentPos, int nextPos) => (nextPos - currentPos + 5) % 6 + 1;

    public object Part2(string input)
    {
        var instructions = input.ToList();
        var instructionLength = instructions.Count;
        var currentPos = 0;
        var sb = new StringBuilder();
        for (int i = 0; i < instructionLength; i++)
        {
            var furthestInstruction = GetFurthestInstruction(currentPos, instructions);
            instructions.Remove(furthestInstruction);
            sb.Append(furthestInstruction);
            currentPos = WayPoints.IndexOf(furthestInstruction);
        }
        return Part1(sb.ToString());
    }
    private static char GetFurthestInstruction(int currentPosition, List<char> instructions)
    {
        for (int i = 0; i < WayPoints.Length; i++)
        {
            var preferredChar = WayPoints[(currentPosition - i + WayPoints.Length) % WayPoints.Length];
            if (instructions.Contains(preferredChar)) return preferredChar;
        }
        throw new InvalidOperationException();
    }
}
