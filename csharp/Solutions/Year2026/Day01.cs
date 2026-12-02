using System.Collections.Concurrent;

namespace AdventOfCode.Solutions.Year2026;

internal class Day01 : ASolution
{
    private ConcurrentDictionary<long, long> _countsById;

    public Day01() : base(01, 2026, "Dusty Shed", true)
    { }

    protected override void Preprocess()
    {
        base.Preprocess();

        _countsById = [];

        foreach (var num in Input.ToIntArray())
        {
            _countsById.AddOrUpdate(num, 1, (key, value) => value += 1);
        }
    }

    protected override object SolvePartOne()
    {
        return _countsById
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1L, (a, s) => a * s.Key);
    }

    protected override object SolvePartTwo()
    {
        return _countsById
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Aggregate(1L, (a, s) => a * s.Key);
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ExampleInput("""
                57
                57
                55
                57
                76
                78
                57
                45
                43
                78
                43
                76
                43
                78
                57
                45
                57
                76
                43
                43
                76
                """, 186276, 193050)
            ];
    }
}
