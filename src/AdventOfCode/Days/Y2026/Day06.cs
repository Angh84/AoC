namespace AdventOfCode.Days.Y2026;

public class Day06 : IDay
{
    public object Part1(string input)
    {
        Dictionary<int, HashSet<int>> lightGraph = ParseGraph(input);
        while (lightGraph.Count > 1)
        {
            lightGraph = RemovePerimeter(lightGraph);
        }
        return lightGraph.Single().Key;
    }

    private static Dictionary<int, HashSet<int>> RemovePerimeter(Dictionary<int, HashSet<int>> lightGraph)
    {
        var perimeterLights = lightGraph.Where(l => l.Value.Count < 4).Select(l => l.Key).ToHashSet();
        var newGraph = new Dictionary<int, HashSet<int>>();
        foreach (var item in lightGraph)
        {
            if (perimeterLights.Contains(item.Key)) continue;
            newGraph.Add(item.Key, [.. item.Value.Where(c => !perimeterLights.Contains(c))]);
        }
        return newGraph;
    }

    private static Dictionary<int, HashSet<int>> ParseGraph(string input)
    {
        var graph = new Dictionary<int, HashSet<int>>();
        foreach (var row in input.Split(Environment.NewLine, StringSplitOptions.TrimEntries))
        {
            var parts = row.Split('-');
            var light = int.Parse(parts[0]);
            foreach (var other in parts[1].Split(',').Select(int.Parse))
            {
                Connect(light, other);
                Connect(other, light);
            }
        }
        return graph;

        void Connect(int a, int b)
        {
            if (!graph.TryGetValue(a, out var neighbours))
                graph[a] = neighbours = [];
            neighbours.Add(b);
        }
    }

    public object Part2(string input)
    {
        return Locate(input, new Vect(47, 30), new Vect(29, 59), new Vect(56, 35), 2026);
    }

    public static Vect Locate(string input, Vect light1, Vect light2, Vect light3, int id)
    {
        var graph = ParseGraph(input);
        var map = PopulateMap(graph);

        var d2 = map[2] - map[1];
        var d3 = map[3] - map[1];
        var dTarget = map[id] - map[1];
        var a = light2 - light1;
        var b = light3 - light1;

        var det = d3.X * d2.Y - d3.Y * d2.X;
        var u = (d2.Y * b - d3.Y * a) / det;
        var v = (d3.X * a - d2.X * b) / det;
        var result = light1 + dTarget.X * u + dTarget.Y * v;
        return result;
    }

    private static Dictionary<int, Vect> PopulateMap(Dictionary<int, HashSet<int>> graph)
    {
        var (map, size, placed) = FillTopRow(graph);
        for (var row = 1; row < size; row++)
        {
            for (var col = 0; col < size; col++)
            {
                var above = map[(col, row - 1)];
                var current = graph[above].Single(n => !placed.Contains(n));
                map.Add((col, row), current);
                placed.Add(current);
            }
        }
        return map.ToDictionary(kv => kv.Value, kv => new Vect(kv.Key.col, kv.Key.row));
    }

    private static (Dictionary<(int col, int row), int> map, int size, HashSet<int> placed) FillTopRow(Dictionary<int, HashSet<int>> graph)
    {
        var current = graph.First(l => l.Value.Count == 2).Key;
        Dictionary<(int col, int row), int> map = new() { [(0, 0)] = current };
        HashSet<int> placed = [current];
        do
        {
            current = graph[current].First(n => !placed.Contains(n) && graph[n].Count < 4);
            map.Add((placed.Count, 0), current);
            placed.Add(current);
        } while (graph[current].Count != 2);
        return (map, placed.Count, placed);
    }
}
