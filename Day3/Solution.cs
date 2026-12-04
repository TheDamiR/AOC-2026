using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AoC.Day3;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var trees = await GetTrees(projectPath);
        var count = 0;

        foreach (var topLeft in trees)
        {
            foreach (var topRight in trees)
            {
                if (topLeft.Row != topRight.Row || topRight.Column <= topLeft.Column)
                    continue;

                var side = topRight.Column - topLeft.Column;

                var bottomLeft = new Tree(topLeft.Row + side, topLeft.Column);
                var bottomRight = new Tree(topRight.Row + side, topRight.Column);

                if (!trees.Contains(bottomLeft) || !trees.Contains(bottomRight))
                    continue;

                count++;
            }
        }

        Console.WriteLine($"-> Result {count}");
    }

    public static async Task Part2(string projectPath)
    {
        var trees = await GetTrees(projectPath);
        var count = 0;

        foreach (var firstCorner in trees)
        {
            foreach (var secondCorner in trees)
            {
                if (firstCorner == secondCorner)
                    continue;

                var rowDelta = secondCorner.Row - firstCorner.Row;
                var columnDelta = secondCorner.Column - firstCorner.Column;

                var thirdCorner = new Tree(secondCorner.Row + columnDelta, secondCorner.Column - rowDelta);
                var fourthCorner = new Tree(firstCorner.Row + columnDelta, firstCorner.Column - rowDelta);

                if (!trees.Contains(thirdCorner) || !trees.Contains(fourthCorner))
                    continue;

                count++;
            }
        }

        Console.WriteLine($"-> Result {count / 4}");
    }

    private static async Task<HashSet<Tree>> GetTrees(string projectPath)
    {
        var map = await File.ReadAllLinesAsync($"{projectPath}/Day3/input.txt");
        var result = new HashSet<Tree>();

        for (var row = 0; row < map.Length; row++)
        {
            var line = map[row];

            for (var column = 0; column < line.Length; column++)
            {
                if (line[column] == '.') //skip ground
                    continue;

                result.Add(new(row, column));
            }
        }

        return result;
    }

    internal sealed record Tree(int Row, int Column)
    {
        public override string ToString()
        {
            return $"r={Row},c={Column}";
        }
    }
}
