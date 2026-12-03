using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AoC.Day2;

public class Solution
{
    private const string PROGRAM = "roygbv";

    public static async Task Part1(string projectPath)
    {
        var instructions = (await File.ReadAllLinesAsync($"{projectPath}/Day2/input.txt"))[0];

        var result = Calculate(instructions);

        Console.WriteLine($"-> Result: {result}");
    }

    public static async Task Part2(string projectPath)
    {
        var instructions = (await File.ReadAllLinesAsync($"{projectPath}/Day2/input.txt"))[0];

        var priority = new List<char>([PROGRAM[0], .. PROGRAM[1..].Reverse()]);
        var newInstructions = new string([.. instructions.OrderBy(priority.IndexOf)]);

        var result = Calculate(newInstructions);

        Console.WriteLine($"-> Result: {result}");
    }

    private static int Calculate(string instructions)
    {
        var total = 0;
        var currentPosition = 0;

        foreach (var i in instructions)
        {
            var targetPosition = PROGRAM.IndexOf(i);
            var step = (targetPosition - currentPosition + 6) % 6;

            if (step == 0)
                step = 6;

            currentPosition = targetPosition;
            total += step;
        }

        return total;
    }
}
