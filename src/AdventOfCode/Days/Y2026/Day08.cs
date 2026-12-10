using System.Text;

namespace AdventOfCode.Days.Y2026;

public class Day08 : IDay
{
    private const long Offset = 100_000_000_000_000;

    public object Part1(string input)
    {
        var parsedInput = ParseInput(input);
        var requiredLength = parsedInput.Start + parsedInput.Length;
        var extendedSeed = ExtendSeed(parsedInput.Seed, requiredLength, 1);
        return extendedSeed.Substring(parsedInput.Start - 1, parsedInput.Length);
    }

    public object Part2(string input)
    {
        var parsedInput = ParseInput(input);
        return CalculateFutureSubString(parsedInput.Seed, parsedInput.Start + Offset, parsedInput.Length);
    }

    private static string ExtendSeed(string parsedInputSeed, int requiredLength, int iteration)
    {
        while (true)
        {
            if (parsedInputSeed.Length >= requiredLength) return parsedInputSeed;

            var partToAdd = parsedInputSeed.Substring(iteration - 1, iteration);
            var sb = new StringBuilder();
            for (var i = partToAdd.Length - 1; i >= 0; i--) sb.Append(partToAdd[i]);
            parsedInputSeed += sb.ToString();
            iteration += 1;
        }
    }

    private static string CalculateFutureSubString(string seed, long start, int length)
    {
        var startIndex = start - 1;
        var sb = new StringBuilder();
        for (var i = startIndex; i < startIndex + length; i++) sb.Append(LetterAt(seed, i));

        return sb.ToString();
    }

    private static char LetterAt(string seed, long position)
    {
        while (position >= seed.Length)
        {
            long blockEnd = seed.Length;
            long step = 0;
            while (blockEnd <= position)
            {
                step++;
                blockEnd += step;
            }

            var indexInBlock = position - (blockEnd - step);
            position = step - 1 + (step - 1 - indexInBlock);
        }

        return seed[(int)position];
    }

    private static Puzzle ParseInput(string input)
    {
        var parts = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries);
        var seed = parts[0].Split(':', StringSplitOptions.TrimEntries)[1];
        var start = int.Parse(parts[1].Split(':', StringSplitOptions.TrimEntries)[1]);
        var length = int.Parse(parts[2].Split(':', StringSplitOptions.TrimEntries)[1]);
        return new(seed, start, length);
    }

    private record Puzzle(string Seed, int Start, int Length);
}
