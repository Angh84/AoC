using Row = (System.Collections.Generic.Dictionary<int, double> Coefficients, double Constant);

namespace AdventOfCode.Days.Y2026;

public class Day07 : IDay
{
    private const double Tolerance = 1e-9;

    public object Part1(string input)
    {
        var rules = ParseInput(input);
        var knownPositions = new Dictionary<string, Vect>();
        return FindPosition("SHOVEL", rules, knownPositions)!.Value.ToString();
    }

    public object Part2(string input)
    {
        var rules = ParseInput(input);

        var nameIndex = new Dictionary<string, int>();

        var xRows = BuildRows(rules, IndexOf, p => p.X);
        var yRows = BuildRows(rules, IndexOf, p => p.Y);

        var x = Solve(xRows, nameIndex["X"]);
        var y = Solve(yRows, nameIndex["X"]);
        return $"{x},{y}";

        int IndexOf(string name)
        {
            return nameIndex.TryGetValue(name, out var i) ? i : nameIndex[name] = nameIndex.Count;
        }
    }

    private static Vect? FindPosition(string name,
        Dictionary<string, List<Rule>> allRules,
        Dictionary<string, Vect> knownPositions)
    {
        if (knownPositions.TryGetValue(name, out var knownPosition)) return knownPosition;
        if (!allRules.TryGetValue(name, out var rules)) return null;

        foreach (var rule in rules)
        {
            var position = Evaluate(rule);
            if (position is null) continue;

            knownPositions.Add(name, position.Value);
            return position;
        }

        return null;

        Vect? Find(string other)
        {
            return FindPosition(other, allRules, knownPositions);
        }

        Vect? Evaluate(Rule rule)
        {
            return (rule.First, rule.Second) switch
            {
                (null, _) => rule.Position,
                ({ } first, null) => Find(first) + rule.Offset,
                ({ } first, { } second) => (Find(first) + Find(second)) / 2
            };
        }
    }

    private static Dictionary<string, List<Rule>> ParseInput(string input)
    {
        var lines = input.Split(Environment.NewLine, StringSplitOptions.TrimEntries);
        var result = new Dictionary<string, List<Rule>>();
        foreach (var line in lines)
        {
            var parts = line.Split("is", StringSplitOptions.TrimEntries);
            var rule = new Rule(parts[1]);
            if (!result.TryAdd(parts[0], [rule]))
                result[parts[0]].Add(rule);
        }

        return result;
    }

    private static List<Row> BuildRows(
        Dictionary<string, List<Rule>> allRules,
        Func<string, int> indexOf,
        Func<Vect, int> selectAxis)
    {
        var rows = new List<Row>();
        foreach (var (name, rules) in allRules)
        {
            foreach (var rule in rules)
            {
                if (rule.First is null)
                    rows.Add((new() { [indexOf(name)] = 1 }, selectAxis(rule.Position)));
                else if (rule.Second is null)
                    rows.Add((new() { [indexOf(name)] = 1, [indexOf(rule.First)] = -1 }, selectAxis(rule.Offset)));
                else
                    rows.Add((new() { [indexOf(name)] = 2, [indexOf(rule.First)] = -1, [indexOf(rule.Second)] = -1 },
                        0));
            }
        }

        return rows;
    }

    private static double Solve(List<Row> rows, int target)
    {
        var rowOfPivot = new Dictionary<int, int>();
        for (var i = 0; i < rows.Count; i++)
        {
            if (rows[i].Coefficients.Count == 0) continue;

            var pivot = rows[i].Coefficients.Keys.First();
            rows[i] = ScaleRow(rows[i], 1 / rows[i].Coefficients[pivot]);
            EliminateFromOthers(rows, i, pivot);
            rowOfPivot[pivot] = i;
        }

        return rows[rowOfPivot[target]].Constant;
    }

    private static void EliminateFromOthers(List<Row> rows, int pivotIndex, int pivot)
    {
        for (var j = 0; j < rows.Count; j++)
        {
            if (j == pivotIndex || !rows[j].Coefficients.TryGetValue(pivot, out var factor)) continue;
            rows[j] = SubtractMultiple(rows[j], rows[pivotIndex], factor);
        }
    }

    private static Row SubtractMultiple(Row row, Row pivotRow, double factor)
    {
        var coefficients = new Dictionary<int, double>(row.Coefficients);
        foreach (var (key, value) in pivotRow.Coefficients)
            AddTo(coefficients, key, -factor * value);

        return (coefficients, row.Constant - factor * pivotRow.Constant);
    }

    private static void AddTo(Dictionary<int, double> coefficients, int key, double delta)
    {
        var sum = coefficients.GetValueOrDefault(key) + delta;
        if (Math.Abs(sum) < Tolerance)
            coefficients.Remove(key);
        else
            coefficients[key] = sum;
    }

    private static Row ScaleRow(Row row, double factor)
    {
        return (row.Coefficients.ToDictionary(kvp => kvp.Key, kvp => kvp.Value * factor), row.Constant * factor);
    }
}

public class Rule
{
    public Rule(string input)
    {
        if (input.StartsWith("between"))
        {
            var parsed = input[8 ..].Split("and", StringSplitOptions.TrimEntries);
            First = parsed[0];
            Second = parsed[1];
        }
        else if (input.StartsWith("at"))
        {
            var parsed = input[3 ..].Split(',', StringSplitOptions.TrimEntries);
            Position = new(int.Parse(parsed[0]), int.Parse(parsed[1]));
        }
        else
        {
            var parsed = input.Split("from", StringSplitOptions.TrimEntries);
            First = parsed[1];
            var coords = parsed[0].Split(',', StringSplitOptions.TrimEntries);
            Offset = new(int.Parse(coords[0]), int.Parse(coords[1]));
        }
    }

    public string? First { get; }
    public string? Second { get; }
    public Vect Position { get; }
    public Vect Offset { get; }
}
