namespace AdventOfCode.Days.Y2026;

public class Day03 : IDay
{
    public object Part1(string input)
    {
        var rows = input.Split(Environment.NewLine);
        var maxSide = Math.Max(rows.Length, rows[0].Length);
        var treeMap = ParseTrees(input);
        var numberOfSquares = 0;
        foreach (var tree in treeMap)
        {
            for (var i = 1; i < maxSide; i++)
            {
                if (MakesSquare(tree, i, treeMap))
                    numberOfSquares++;
            }
        }

        return numberOfSquares;
    }

    public object Part2(string input)
    {
        var treeMap = ParseTrees(input);
        var treeArray = treeMap.ToArray();
        var counter = 0;
        for (var i = 0; i < treeArray.Length; i++)
        {
            for (var j = i + 1; j < treeArray.Length; j++)
            {
                var firstTree = treeArray[i];
                var secondTree = treeArray[j];
                (int x, int y) delta = (secondTree.x - firstTree.x, secondTree.y - firstTree.y);
                var thirdTree = (firstTree.x - delta.y, firstTree.y + delta.x);
                var fourthTree = (secondTree.x - delta.y, secondTree.y + delta.x);
                if (treeMap.Contains(thirdTree) && treeMap.Contains(fourthTree))
                    counter++;
            }
        }

        return counter / 2;
    }

    private static HashSet<(int x, int y)> ParseTrees(string input)
    {
        var rows = input.Split(Environment.NewLine);
        var map = new HashSet<(int x, int y)>();
        var currY = 0;
        foreach (var row in rows)
        {
            var currX = 0;
            foreach (var c in row)
            {
                if (c == '#')
                    map.Add((currX, currY));
                currX++;
            }

            currY++;
        }

        return map;
    }

    private static bool MakesSquare((int x, int y) tree, int sideLength, HashSet<(int x, int y)> treeMap)
    {
        return treeMap.Contains((tree.x, tree.y + sideLength))
            && treeMap.Contains((tree.x + sideLength, tree.y))
            && treeMap.Contains((tree.x + sideLength, tree.y + sideLength));
    }
}
