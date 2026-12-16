using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace AdventOfCode.Solutions.Year2026;

internal class Day07 : ASolution
{
    public Day07() : base(07, 2026, "Lava Flows", true)
    { }

    protected override object SolvePartOne()
    {
        Dictionary<string, string> lineSplits = [];
        foreach (var line in InputByNewLine)
        {
            var m = Regex.Match(line, @"(\w+) (.*)");
            lineSplits[m.Groups[1].Value] = m.Groups[2].Value;
        }

        return GetLocation("SHOVEL", lineSplits, []);
    }

    protected override object SolvePartTwo()
    {
        return null;
    }

    private Point GetLocation(string item, Dictionary<string, string> lines, Dictionary<string, Point> knownLocations)
    {
        if (knownLocations.TryGetValue(item, out var finalLocation))
        {
            return finalLocation;
        }


        if (lines.TryGetValue(item, out string line))
        {
            lines.Remove(line);
            if (line.Contains("between"))
            {
                var m = Regex.Match(line, @"between (\w+) and (\w+)");
                var left = m.Groups[1].Value;
                var right = m.Groups[2].Value;

                var leftLocation = GetLocation(left, lines, knownLocations);
                var rightLocation = GetLocation(right, lines, knownLocations);

                var temp = leftLocation + rightLocation;

                knownLocations[item] = new Point(temp.X / 2, temp.Y / 2);
            }
            else if (line.Contains("from"))
            {
                var m = Regex.Match(line, @"is (.*) from (\w+)");

                var right = m.Groups[2].Value;
                var offset = Point.Parse(m.Groups[1].Value);

                var rightLocation = GetLocation(right, lines, knownLocations);

                var itemLocation = rightLocation + offset;
                knownLocations[item] = itemLocation;

            }
            else
            {
                var m = Regex.Match(line, @"at (.*)");

                var itemLocation = Point.Parse(m.Groups[1].Value);
                knownLocations[item] = itemLocation;

            }

        }

        return knownLocations[item];

    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ("""
                A is at 10606,13707
                B is +17,-161 from A
                C is -91,+60 from D
                E is at 10379,13888
                G is +0,-0 from H
                SHOVEL is between F and C
                F is at 9960,13817
                D is between E and B
                """, new Point(10185, 13797))
            ];
    }
}
