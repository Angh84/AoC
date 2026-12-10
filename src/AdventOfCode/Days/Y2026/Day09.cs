namespace AdventOfCode.Days.Y2026;

public class Day09 : IDay
{
    private static (int x, int y) up = (0,-1);
    private static (int x, int y) down = (0,1);

    private static (int x, int y) left = (-1,0);

    private static (int x, int y) right = (1,0);
    
    private readonly Dictionary<char, List<(int x, int y)>> traces = new()
    {
        {'|', [up, down]},
        {'-', [left, right]},
        {'F', [right, down]},
        {'7', [left, down]},
        {'L', [right, up]},
        {'J', [left, up]},
    };

    public object Part1(string input)
    {
        return CalculatePrintingCost(SolveMap(ParseMap(input)));
    }

    private Dictionary<(int x, int y), char> SolveMap(Dictionary<(int x, int y), char> map)
    {
        var result = new Dictionary<(int x, int y), char>(map);
        var collapsing = true;
        while (collapsing)
        {
            collapsing = false;
            foreach (var position in result.Where(i => i.Value == '.').Select(i => i.Key).ToList())
            {
                var possibleTraces = GetPossibleTraces(new(position, '.'), result);
                if (possibleTraces.Value.Count == 1)
                {
                    collapsing = true;
                    result[position] = possibleTraces.Value.First();
                }
            }
        }
        return result;
    }

    private KeyValuePair<(int x, int y), List<char>> GetPossibleTraces(KeyValuePair<(int x, int y), char> item, Dictionary<(int x, int y), char> map)
    {
        List<(int x, int y)> directions = [up, down, left, right];
        if (item.Value != '.')
            return new KeyValuePair<(int x, int y), List<char>>(item.Key, [item.Value]);

        List<(int x, int y)> mustConnect = [];
        List<(int x, int y)> possibleConnect = [];
        List<char> possibleTraces = [];
        foreach (var d in directions)
        {
             _ = map.TryGetValue((item.Key.x + d.x, item.Key.y+ d.y), out var neighbour);
             switch (neighbour)
            {
                case '#':
                case '\0':
                break;
                case '.':
                    possibleConnect.Add(d);
                break;
                default:
                    _ = traces.TryGetValue(neighbour, out var connections);
                    if(connections.Any( i => i.x == -d.x && i.y == -d.y))
                    {
                        possibleConnect.Add(d);
                        mustConnect.Add(d);
                    }
                break;
            }
        }
            foreach (var trace in traces.Keys)
            {
              var r1 = traces[trace].All(possibleConnect.Contains);
              var r2 = mustConnect.All(d => traces[trace].Contains(d)); 
              if(r1 && r2)
                possibleTraces.Add(trace);
            }

        return new KeyValuePair<(int x, int y), List<char>>(item.Key, [.. possibleTraces]);    
    }

    private static long CalculatePrintingCost(Dictionary<(int x, int y), char> map)
    {
        Dictionary<char, int> baseCosts = new()
        {
            { '|', 2 },
            { '-', 3 },
            { 'F', 5 },
            { '7', 7 },
            { 'L', 11 },
            { 'J', 13 }
        };
        long result = 0;
        foreach (var position in map)
        {
            if(baseCosts.TryGetValue(position.Value, out var baseCost)){
                var factor = (position.Key.x - 1) * 1000 + position.Key.y -1 + 1;
                result += factor * baseCost;
            }
        }
        return result;
    }

    private static Dictionary<(int x, int y), char> ParseMap(string input)
    {
        var result = new Dictionary<(int x, int y), char>();
        var rows = input.Split(Environment.NewLine,StringSplitOptions.TrimEntries);
        for (int rowIndex = 1; rowIndex <= rows.Length; rowIndex++)
        {
            var row = rows[rowIndex-1];
            for (int colindex = 1; colindex <= row.Length; colindex++)
            {
                var character = row[colindex-1];
                result.Add((colindex, rowIndex), character);
            }
        }
        return result;
    }

    public object Part2(string input)
    {
        var map = ParseMap(input);
        var solvedMap = SolveFullMap(map);
        var printingCost = CalculatePrintingCost(solvedMap);
        return printingCost;
    }

    private Dictionary<(int x, int y), char> SolveFullMap(Dictionary<(int x, int y), char> map)
    {
        var numberOfTraces = map.Count(i => i.Value != '#');
        Stack<(Dictionary<(int x, int y), char> map, (int x, int y)? guessed)> candidates = new();
        candidates.Push((map, null));

        while (candidates.Count > 0)
        {
            var (candidate, guessed) = candidates.Pop();
            var partial = SolveMap(candidate);
            if (ClosesSmallLoop(candidate, partial, guessed, numberOfTraces))
                continue;
            if (IsComplete(partial))
                return partial;
            var lowestEntropiPosition = GetLowestEntropy(partial);
            if (lowestEntropiPosition.HasValue)
            {
                foreach (var guess in lowestEntropiPosition.Value.Item2)
                {
                    var mapCopy = CopyMapWithGuess(lowestEntropiPosition.Value.Item1, guess, partial);
                    candidates.Push((mapCopy, lowestEntropiPosition.Value.Item1));
                }
            }
        }
        throw new InvalidDataException("cant find solution");
    }

    private bool ClosesSmallLoop(Dictionary<(int x, int y), char> candidate, Dictionary<(int x, int y), char> partial, (int x, int y)? guessed, int numberOfTraces)
    {
        var newlyDecided = partial
            .Where(i => i.Value != '.' && i.Value != '#' && candidate[i.Key] == '.')
            .Select(i => i.Key);
        if (guessed.HasValue)
            newlyDecided = newlyDecided.Append(guessed.Value);

        foreach (var position in newlyDecided)
        {
            var length = LoopLength(partial, position);
            if (length < numberOfTraces)
                return true;
        }
        return false;
    }

    private int? LoopLength(Dictionary<(int x, int y), char> partial, (int x, int y) start)
    {
        var current = start;
        var incomingDir = traces[partial[start]].First();
        var steps = 0;
        do
        {
            var outgoingDir = traces[partial[current]].First(i => i != incomingDir);
            current = (current.x + outgoingDir.x, current.y + outgoingDir.y);
            if (partial[current] == '.')
                return null;
            incomingDir = (-outgoingDir.x, -outgoingDir.y);
            steps++;
        } while (current != start);
        return steps;
    }

    private bool IsComplete(Dictionary<(int x, int y), char> partial)
    {
        if(partial.Any(i => i.Value == '.')) return false;
        var numberOfTraces = partial.Count(i => i.Value != '#');
        var startPosition = partial.First(i => i.Value != '#');
        var currentPosition = startPosition;
        var incomingDir = traces[currentPosition.Value].First();
        var numberOfSteps = 0;
        while (true)
        {
            var outgoingDir = traces[currentPosition.Value].First(i => i != incomingDir);
            var nextCoord = (currentPosition.Key.x + outgoingDir.x , currentPosition.Key.y + outgoingDir.y);
            currentPosition = new(nextCoord, partial[nextCoord]);
            numberOfSteps ++;
            incomingDir = (-outgoingDir.x, -outgoingDir.y);
            if (currentPosition.Key == startPosition.Key) break;
        }
        if (numberOfSteps < numberOfTraces) return false;
        return true;
    }

    private static Dictionary<(int x, int y), char> CopyMapWithGuess((int x, int y) position, char guess, Dictionary<(int x, int y), char> partial)
    {
        var result = new Dictionary<(int x, int y), char>(partial)
        {
            [position] = guess
        };
        return result;
    }

    private ((int x, int y), List<char>)? GetLowestEntropy(Dictionary<(int x, int y), char> partial)
    {
        var positionsToCheck = partial.Where(i => i.Value == '.');
        Dictionary<(int x, int y), List<char>> positions = [];
        foreach (var pos in positionsToCheck)
        {
            var res = GetPossibleTraces(pos,partial);
            positions.Add(res.Key, res.Value);
        }
        if (positions.Count == 0)
            return null;
        var lowestEntropy = positions.OrderBy(i => i.Value.Count).First();
        if(lowestEntropy.Value.Count== 0) 
            return null;
        return (lowestEntropy.Key, lowestEntropy.Value);
    }
}
