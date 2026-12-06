using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AoC.Day5;

public partial class Solution
{
    [GeneratedRegex(@"\[(.*?)\]")]
    private static partial Regex PairsRegex { get; }

    public static async Task Part1(string projectPath)
    {
        var buttons = await GetButtons(projectPath);

        var values = new HashSet<long> { 0 };

        for (var i = 0; i < 3; i++)
        {
            foreach (var number in values.ToList())
            {
                foreach (var button in buttons)
                {
                    values.Add(PressButton(number, button));
                }
            }
        }

        Console.WriteLine($"-> Result {values.Sum()}");
    }

    public static async Task Part2(string projectPath)
    {
        var buttons = await GetButtons(projectPath);

        var values = new HashSet<long> { 0 };
        var added = true;

        while (added)
        {
            added = false;

            foreach (var number in values.ToList())
            {
                foreach (var button in buttons)
                {
                    var next = PressButton(number, button);

                    if (next >= 10_000)
                        continue;

                    if (values.Add(next))
                    {
                        added = true;
                    }
                }
            }
        }

        Console.WriteLine($"-> Result {values.Sum()}");
    }

    private static async Task<string[]> GetButtons(string projectPath)
    {
        return [.. PairsRegex
            .Matches((await File.ReadAllLinesAsync($"{projectPath}/Day5/input.txt"))[0])
            .Select(x => x.Value.Replace("[", string.Empty).Replace("]", string.Empty))
        ];
    }

    private static long PressButton(long displayValue, string button)
    {
        if (button.StartsWith('*'))
        {
            return displayValue * long.Parse(button.TrimStart('*'));
        }
        else if (button.StartsWith('/'))
        {
            return displayValue / long.Parse(button.TrimStart('/'));
        }
        else if (button.Contains("->"))
        {
            var parts = button.Split("->");

            var n1 = parts[0];
            var n2 = parts[1];

            var replaced = displayValue.ToString();

            replaced = replaced.Replace(n1, n2);

            return long.Parse(replaced);
        }
        else if (button == "oct")
        {
            return long.Parse(Convert.ToString(displayValue, 8));
        }
        else if (button == "bksp")
        {
            return displayValue / 10;
        }
        else //[A]
        {
            return displayValue == 0
               ? long.Parse(button)
               : long.Parse($"{displayValue}{button}");
        }
    }
}
