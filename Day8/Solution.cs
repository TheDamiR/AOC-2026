using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AoC.Day8;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var parameters = await Get(projectPath);

        var seed = parameters.Seed;

        var pwdStart = parameters.PasswordStart - 1;
        var pwdLength = parameters.PasswordLength;

        var copy = 1;

        while (seed.Length < pwdStart + pwdLength)
        {
            var index = copy - 1;
            var length = Math.Min(copy, seed.Length - index);

            for (var i = length - 1; i >= 0; i--)
            {
                seed += seed[index + i];
            }

            copy++;
        }

        var password = seed.Substring(pwdStart, pwdLength);

        Console.WriteLine($"-> Result {password}");
    }

    public static async Task Part2(string projectPath)
    {
        var parameters = await Get(projectPath);

        var seed = parameters.Seed;

        var pwdStart = (100_000_000_000_000L + parameters.PasswordStart) - 1;
        var pwdLength = parameters.PasswordLength;

        var copy = 1L;
        var lengths = new List<long> { seed.Length };

        while (lengths[^1] <= pwdStart + pwdLength - 1)
        {
            var prev = lengths[^1];
            var index = copy - 1;
            var added = Math.Min(copy, prev - index);

            lengths.Add(prev + added);

            copy++;
        }

        var result = new char[pwdLength];

        for (var i = 0; i < pwdLength; i++)
        {
            var pos = pwdStart + i;

            for (var step = lengths.Count - 1; step >= 1; step--)
            {
                var prev = lengths[step - 1];

                if (pos >= prev)
                {
                    var offset = pos - prev;
                    var added = lengths[step] - prev;
                    var index = step - 1;

                    pos = index + (added - 1 - offset);
                }
            }

            result[i] = seed[(int)pos];
        }

        var password = new string(result);

        Console.WriteLine($"-> Result {password}");
    }

    private static async Task<PasswordParameters> Get(string projectPath)
    {
        static string Split(string value) => value.Split(": ", 2)[1];

        var lines = await File.ReadAllLinesAsync($"{projectPath}/Day8/input.txt");

        return new()
        {
            Seed = Split(lines[0]),
            PasswordStart = int.Parse(Split(lines[1])),
            PasswordLength = int.Parse(Split(lines[2]))
        };
    }

    internal sealed class PasswordParameters
    {
        public string Seed { get; set; }
        public int PasswordStart { get; set; }
        public int PasswordLength { get; set; }
    }
}
