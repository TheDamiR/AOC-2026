using System;
using System.IO;
using System.Threading.Tasks;

namespace AoC.Day4;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var barCodes = await File.ReadAllLinesAsync($"{projectPath}/Day4/input.txt");
        var count = GetInstructions(barCodes);

        Console.WriteLine($"-> Result {count}");
    }

    public static async Task Part2(string projectPath)
    {
        var barCode = string.Join(
            string.Empty,
            await File.ReadAllLinesAsync($"{projectPath}/Day4/input.txt")
        );

        var count = GetInstructions([barCode]);

        Console.WriteLine($"-> Result {count}");
    }

    private static int GetInstructions(string[] barCodes)
    {
        var result = 0;

        foreach (var barCode in barCodes)
        {
            for (var length = 1; length <= barCode.Length; length++)
            {
                var pattern = new char[length];
                var isValid = true;

                for (var i = 0; i < barCode.Length; i++)
                {
                    var current = barCode[i];

                    if (current == '?')
                        continue;

                    var slot = i % length;

                    if (pattern[slot] == '\0')
                    {
                        pattern[slot] = current;
                    }
                    else if (pattern[slot] != current)
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    result += length;
                    break;
                }
            }
        }

        return result;
    }
}
