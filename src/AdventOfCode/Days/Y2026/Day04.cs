namespace AdventOfCode.Days.Y2026;

public class Day04 : IDay
{
    public object Part1(string input)
    {
        return input.Split(Environment.NewLine).Sum(CalculateMinimumInstructionLength);
    }

    public object Part2(string input)
    {
        return CalculateMinimumInstructionLength(input.Replace(Environment.NewLine, string.Empty));
    }

    private static int CalculateMinimumInstructionLength(string row)
    {
        for (var instructionLength = 1; instructionLength <= row.Length; instructionLength++)
        {
            if (InstructionLengthIsValid(instructionLength, row))
                return instructionLength;
        }

        return row.Length;
    }

    private static bool InstructionLengthIsValid(int instructionLength, string row)
    {
        for (var instructionNumber = 0; instructionNumber < instructionLength; instructionNumber++)
        {
            var charsToCheck = new List<char>();
            for (var j = instructionNumber; j < row.Length; j += instructionLength)
                charsToCheck.Add(row[j]);

            var charToMatch = charsToCheck.FirstOrDefault(i => i != '?');
            if (!charsToCheck.All(c => c == '?' || c == charToMatch))
                return false;
        }

        return true;
    }
}
