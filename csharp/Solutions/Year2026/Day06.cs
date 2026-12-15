using System.Collections.Concurrent;
using System.Diagnostics;

namespace AdventOfCode.Solutions.Year2026;

internal class Day06 : ASolution
{
    public Day06() : base(06, 2026, "Obscurred Airfield", true)
    { }

    protected override object SolvePartOne()
    {
        ConcurrentDictionary<int, Node> _currentNodes = [];
        foreach (var line in InputByNewLine)
        {
            (var leftLight, var rightLights) = line.SplitInTwo('-');

            var left = int.Parse(leftLight);
            var leftNode = _currentNodes.GetOrAdd(left, new Node(left));

            foreach (var right in rightLights.ToIntArray(','))
            {
                var rightNode = _currentNodes.GetOrAdd(right, new Node(right));
                leftNode.AddConnection(rightNode);
            }
        }

        while (_currentNodes.Count > 1)
        {
            var nodesToRemove = _currentNodes.Where(kvp => kvp.Value.Connected.Count < 4).Select(kvp => kvp.Value).ToArray();
            foreach (var toRemove in nodesToRemove)
            {
                foreach (var connection in toRemove.Connected.ToArray())
                {
                    toRemove.RemoveConnection(connection);
                }

                _currentNodes.Remove(toRemove.Value, out _);
            }
        }

        return _currentNodes.First().Value.Value;
    }

    protected override object SolvePartTwo()
    {
        return null;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new("""
                7-8
                6-9,8
                1-4,6
                5-7,6,2
                9-2,4
                3-1
                8-3
                """, partOne: 6)
            ];
    }

    [DebuggerDisplay("{Value}, Count: {Connected.Count}")]
    private class Node(int value)
    {
        private readonly HashSet<Node> _connections = [];

        public int Value { get; } = value;

        public IReadOnlySet<Node> Connected => _connections;

        public void AddConnection(Node other)
        {
            _connections.Add(other);
            other._connections.Add(this);
        }

        public void RemoveConnection(Node other)
        {
            _connections.Remove(other);
            other._connections.Remove(this);
        }

        public override int GetHashCode() => Value;
    }
}
