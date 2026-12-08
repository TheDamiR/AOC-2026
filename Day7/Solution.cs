using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AoC.Day7;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var shovel = await Resolve("SHOVEL", projectPath);

        if (shovel == null)
        {
            Console.WriteLine("Not found!");
            return;
        }

        Console.WriteLine($"-> Result {shovel.X},{shovel.Y}");
    }

    public static async Task Part2(string projectPath)
    {
        var x = await Resolve("X", projectPath);

        if (x == null)
        {
            Console.WriteLine("Not found!");
            return;
        }

        Console.WriteLine($"-> Result {x.X},{x.Y}");
    }

    private static async Task<Coordinate> Resolve(string key, string projectPath)
    {
        //Algo: Gauss Jordan

        var lines = await File.ReadAllLinesAsync($"{projectPath}/Day7/input.txt");
        var pivots = new Dictionary<string, (Dictionary<string, double> Coefficients, Coordinate Result)>();

        foreach (var line in lines)
        {
            var parts = line.Split(' ', count: 2);

            var location = parts[0];
            var rule = parts[1];

            parts = rule.Split(' ');

            var coefficients = new Dictionary<string, double> { [location] = 1 };
            var result = new Coordinate(0, 0);

            if (parts.Contains("is") && parts.Contains("at"))
            {
                //location = x,y
                var coords = parts[2].Split(',');

                result.X = double.Parse(coords[0]);
                result.Y = double.Parse(coords[1]);
            }
            else if (parts.Contains("is") && parts.Contains("between"))
            {
                //2 * location - location1 - location2 = 0
                var location1 = parts[2];
                var location2 = parts[4];

                coefficients[location] = 2;
                coefficients[location1] = coefficients.GetValueOrDefault(location1) - 1;
                coefficients[location2] = coefficients.GetValueOrDefault(location2) - 1;
            }
            else if (parts.Contains("is") && parts.Contains("from"))
            {
                //location - location1 = offset
                var offsets = parts[1]
                    .Split(',')
                    .Select(double.Parse)
                    .ToArray();

                var location1 = parts[3];

                coefficients[location1] = coefficients.GetValueOrDefault(location1) - 1;

                result.X = offsets[0];
                result.Y = offsets[1];
            }

            foreach (var name in coefficients.Keys.ToList())
            {
                if (!pivots.TryGetValue(name, out var pivot))
                    continue;

                var factor = coefficients[name];

                foreach (var (pivotName, pivotCoefficient) in pivot.Coefficients)
                {
                    coefficients[pivotName] = coefficients.GetValueOrDefault(pivotName) - factor * pivotCoefficient;
                }

                result.X -= factor * pivot.Result.X;
                result.Y -= factor * pivot.Result.Y;
            }

            foreach (var name in coefficients.Keys.ToList())
            {
                if (Math.Abs(coefficients[name]) < 1e-9)
                    coefficients.Remove(name);
            }

            if (coefficients.Count == 0)
                continue;

            var newPivot = coefficients.Keys.First();
            var divisor = coefficients[newPivot];

            foreach (var name in coefficients.Keys.ToList())
            {
                coefficients[name] /= divisor;
            }

            result.X /= divisor;
            result.Y /= divisor;

            foreach (var pivot in pivots.Values)
            {
                if (!pivot.Coefficients.TryGetValue(newPivot, out var factor))
                    continue;

                foreach (var (name, coefficient) in coefficients)
                {
                    pivot.Coefficients[name] = pivot.Coefficients.GetValueOrDefault(name) - factor * coefficient;
                }

                foreach (var name in pivot.Coefficients.Keys.ToList())
                {
                    if (Math.Abs(pivot.Coefficients[name]) < 1e-9)
                        pivot.Coefficients.Remove(name);
                }

                pivot.Result.X -= factor * result.X;
                pivot.Result.Y -= factor * result.Y;
            }

            pivots[newPivot] = (coefficients, result);
        }

        if (!pivots.TryGetValue(key, out var solved) || solved.Coefficients.Count > 1)
            return null;

        return solved.Result;
    }

    internal sealed class Coordinate(double x, double y)
    {
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
    }
}