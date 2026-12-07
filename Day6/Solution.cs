using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AoC.Day6;

public class Solution
{
    public static async Task Part1(string projectPath)
    {
        var (connections, size) = await GetManual(projectPath);

        var center = -1;

        for (var i = 0; i < (size - 1) / 2; i++)
        {
            var layer = connections
                .Where(kvp => kvp.Value.Count <= 3)
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var node in layer)
            {
                foreach (var neighbor in connections[node])
                {
                    connections[neighbor].Remove(node);
                }

                connections.Remove(node);
            }

            if (connections.Count == 1)
            {
                center = connections.Keys.First();
            }
        }

        Console.WriteLine($"-> Result {center}");
    }

    public static async Task Part2(string projectPath)
    {
        var (connections, size) = await GetManual(projectPath);

        var grid = new int[size, size];

        var coords = new Dictionary<int, (int r, int c)>();

        void PlaceNode(int node, int r, int c)
        {
            grid[r, c] = node;
            coords[node] = (r, c);
        }

        var topLeft = connections.First(kvp => kvp.Value.Count == 2).Key;

        PlaceNode(topLeft, 0, 0);

        var cornerNeighbors = connections[topLeft].ToList();

        PlaceNode(cornerNeighbors[0], 0, 1);
        PlaceNode(cornerNeighbors[1], 1, 0);

        for (var c = 1; c < size - 1; c++)
        {
            var current = grid[0, c];

            var next = connections[current].First(n =>
                !coords.ContainsKey(n) &&
                connections[n].Count <= 3
            );

            PlaceNode(next, 0, c + 1);
        }

        for (var r = 1; r < size - 1; r++)
        {
            var current = grid[r, 0];

            var next = connections[current].First(n =>
                !coords.ContainsKey(n) &&
                connections[n].Count <= 3
            );

            PlaceNode(next, r + 1, 0);
        }

        for (var r = 1; r < size; r++)
        {
            for (var c = 1; c < size; c++)
            {
                var up = grid[r - 1, c];
                var left = grid[r, c - 1];

                var next = connections[up].First(n =>
                    !coords.ContainsKey(n) &&
                    connections[left].Contains(n)
                );

                PlaceNode(next, r, c);
            }
        }

        var (r1, c1) = coords[1];
        var (r2, c2) = coords[2];
        var (r3, c3) = coords[3];

        var X1 = 47d;
        var Y1 = 30d;

        var X2 = 29d;
        var Y2 = 59d;

        var X3 = 56d;
        var Y3 = 35d;

        var dr2 = r2 - r1;
        var dc2 = c2 - c1;

        var dr3 = r3 - r1;
        var dc3 = c3 - c1;

        var dX2 = X2 - X1;
        var dY2 = Y2 - Y1;

        var dX3 = X3 - X1;
        var dY3 = Y3 - Y1;

        var det = dr2 * dc3 - dr3 * dc2;

        var a = (dX2 * dc3 - dX3 * dc2) / det;
        var b = (dr2 * dX3 - dr3 * dX2) / det;
        var d = (dY2 * dc3 - dY3 * dc2) / det;
        var e = (dr2 * dY3 - dr3 * dY2) / det;

        if (!coords.TryGetValue(2026, out var target))
        {
            Console.WriteLine("Not found!");
            return;
        }

        var (rTarget, cTarget) = target;

        var X = (int)Math.Round(X1 + a * (rTarget - r1) + b * (cTarget - c1));
        var Y = (int)Math.Round(Y1 + d * (rTarget - r1) + e * (cTarget - c1));

        Console.WriteLine($"-> Result {X},{Y}");
    }

    private static async Task<(Dictionary<int, HashSet<int>> Connections, int Size)> GetManual(string projectPath)
    {
        var manual = await File.ReadAllLinesAsync($"{projectPath}/Day6/input.txt");

        var connections = new Dictionary<int, HashSet<int>>();

        foreach (var line in manual)
        {
            var parts = line.Split('-');

            var id = int.Parse(parts[0]);
            var related = parts[1].Split(',').Select(int.Parse);

            if (!connections.ContainsKey(id))
                connections[id] = [];

            foreach (var relatedId in related)
            {
                connections[id].Add(relatedId);

                if (!connections.ContainsKey(relatedId))
                    connections[relatedId] = [];

                connections[relatedId].Add(id);
            }
        }

        var size = (int)Math.Sqrt(connections.Count);

        return (connections, size);
    }
}
