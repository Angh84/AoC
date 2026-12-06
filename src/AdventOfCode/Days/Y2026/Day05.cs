namespace AdventOfCode.Days.Y2026;

public class Day05 : IDay
{
    public object Part1(string input)
    {
        List<IButton> buttons = ParseButtons(input);
        return Enumerable
            .Range(0, 3)
            .Aggregate((HashSet<long>)[0], (current, _) => PushAllButtons(buttons, current))
            .Sum();
    }

    private static List<IButton> ParseButtons(string input)
    {
        return input
            .Split(" ", StringSplitOptions.TrimEntries)
            .Select(i => ParseButton(i.Trim([']', '['])))
            .ToList();
    }

    private static IButton ParseButton(string input)
    {
        return input switch
        {
            "oct" => new OctalButton(),
            "bksp" => new BackspaceButton(),
            ['*', .. var rest] => new MultiplyButton(rest),
            ['/', .. var rest] => new DivideButton(rest),
            _ when input.Contains("->") => new ReplaceButton(input),
            _ when long.TryParse(input, out var number) => new NumberButton(number),
            _ => throw new InvalidOperationException($"Cant parse input {input}"),
        };
    }

    private static HashSet<long> PushAllButtons(List<IButton> buttons, HashSet<long> values) => [.. values.SelectMany(v => buttons.Select(b => b.Press(v))).Union(values)];

    public object Part2(string input)
    {
        List<IButton> buttons = ParseButtons(input);

        HashSet<long> allNumbers = CalculateAllNumbers(buttons);
        return allNumbers.Sum();
    }

    private static HashSet<long> CalculateAllNumbers(List<IButton> buttons)
    {
        HashSet<long> seen = [0];
        var queue = new Queue<long>([0]);
        while (queue.TryDequeue(out var value))
        {
            foreach (var button in buttons)
            {
                var next = button.Press(value);
                if (next <= 9999 && seen.Add(next))
                    queue.Enqueue(next);
            }
        }
        return seen;
    }

}

internal class OctalButton : IButton
{
    public long Press(long currentValue) => long.Parse(Convert.ToString(currentValue, 8));
}

internal class BackspaceButton : IButton
{
    public long Press(long currentValue) => currentValue / 10;
}

internal class MultiplyButton(string input) : IButton
{
    private readonly long value = long.Parse(input);

    public long Press(long currentValue) => currentValue * value;
}

internal class DivideButton(string input) : IButton
{
    private readonly long value = long.Parse(input);

    public long Press(long currentValue) => currentValue / value;
}

internal class ReplaceButton : IButton
{
    private readonly long originalValue;
    private readonly long newValue;

    public ReplaceButton(string input)
    {
        var parts = input.Split("->", StringSplitOptions.TrimEntries);
        originalValue = long.Parse(parts[0]);
        newValue = long.Parse(parts[1]);
    }

    public long Press(long currentValue) => long.Parse(currentValue.ToString().Replace(originalValue.ToString(), newValue.ToString()));
}

internal class NumberButton(long input) : IButton
{
    private readonly long value = input;

    public long Press(long currentValue) => long.Parse(currentValue.ToString() + value.ToString());
}

internal interface IButton
{
    public long Press(long currentValue);
}
