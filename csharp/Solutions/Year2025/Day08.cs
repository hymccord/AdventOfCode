using System.Collections.Concurrent;
using System.Numerics;

namespace AdventOfCode.Solutions.Year2025;

using Point3D = (long X, long Y, long Z);

internal class Day08 : ASolution
{
    private List<Point3D> _junctions;
    private PriorityQueue<(Point3D, Point3D), long> _toProcess = new PriorityQueue<(Point3D, Point3D), long>();
    private Dictionary<Point3D, HashSet<Point3D>> _circuits = [];

    public Day08() : base(08, 2025, "Playground", true)
    { }

    protected override void Preprocess()
    {
        _junctions = InputByNewLine
            .Select(s => s.ToIntArray(','))
            .Select(a => new Point3D(a[0], a[1], a[2]))
            .ToList();

        for (int i = 0; i < _junctions.Count - 1; i++)
        {
            var one = _junctions[i];
            _circuits[one] = [one];
            for (int j = i + 1; j < _junctions.Count; j++)
            {
                var two = _junctions[j];
                _circuits[two] = [two];
                _toProcess.Enqueue((one, two), SqrDistance(one, two));
            }
        }
    }

    protected override object SolvePartOne()
    {
        int numWires = RunningSamples ? 10 : 1000;

        for (int i = 0; i < numWires; i++)
        {
            _ = ProcessOnePair();
        }

        return _circuits
            .Select(kvp => kvp.Value)
            .ToHashSet()
            .OrderByDescending(s => s.Count)
            .Take(3)
            .Aggregate(1, (a, s) => a * s.Count);
    }

    protected override object SolvePartTwo()
    {
        while (true)
        {
            (var one, var two) = ProcessOnePair();

            if (_circuits.Any(kvp => kvp.Value.Count == _junctions.Count))
            {
                return one.X * two.X;
            }
        }

        throw new InvalidProgramException();
    }

    private (Point3D, Point3D) ProcessOnePair()
    {
        (var one, var two) = _toProcess.Dequeue();
        var onePoints = _circuits[one];
        var twoPoints = _circuits[two];

        if (_circuits[one].SequenceEqual(_circuits[two]))
        {
            return default;
        }

        HashSet<Point3D> newSet = onePoints.Union(twoPoints).ToHashSet();

        foreach (var vec in newSet)
        {
            _circuits[vec] = newSet;
        }

        return (one, two);
    }

    private static long SqrDistance(Point3D left, Point3D right)
    {
        var dx = left.X - right.X;
        var dy = left.Y - right.Y;
        var dz = left.Z - right.Z;

        return dx * dx + dy * dy + dz * dz;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ("""
                162,817,812
                57,618,57
                906,360,560
                592,479,940
                352,342,300
                466,668,158
                542,29,236
                431,825,988
                739,650,466
                52,470,668
                216,146,977
                819,987,18
                117,168,530
                805,96,715
                346,949,466
                970,615,88
                941,993,340
                862,61,35
                984,92,344
                425,690,689
                """,
                partOne: 40, partTwo: 25272)
            ];
        // 107256180 - too high
    }
}
