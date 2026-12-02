using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AoC.Day1;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var counts = await Count(projectPath);

        var result = 1;

        foreach (var id in counts.OrderByDescending(x => x.Value).Take(3))
        {
            result *= id.Key;
        }

        Console.WriteLine($"-> Result: {result}");
    }

    public static async Task Part2(string projectPath)
    {
        var counts = await Count(projectPath);

        var result = 1;

        foreach (var id in counts.OrderBy(x => x.Value).Take(3))
        {
            result *= id.Key;
        }

        Console.WriteLine($"-> Result: {result}");
    }

    private static async Task<Dictionary<int, int>> Count(string projectPath)
    {
        var lines = await File.ReadAllLinesAsync($"{projectPath}/Day1/input.txt");

        var counts = new Dictionary<int, int>();

        foreach (var line in lines)
        {
            var id = int.Parse(line);

            if (!counts.TryGetValue(id, out int value))
            {
                value = 0;
                counts.Add(id, value);
            }

            counts[id] = ++value;
        }

        return counts;
    }
}