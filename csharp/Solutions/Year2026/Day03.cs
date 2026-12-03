namespace AdventOfCode.Solutions.Year2026;

internal class Day03 : ASolution
{
    private char[,] _grid;
    private HashSet<Point> _trees;
    private int _maxCol;
    private int _maxRow;

    public Day03() : base(03, 2026, "Foggy Forest", false)
    { }

    protected override void Preprocess()
    {
        _grid = Input.To2DCharArray();
        _trees = _grid.GetPointHashset('#');
    }

    protected override object SolvePartOne()
    {
        int count = 0;

        foreach (var tree in _trees)
        {
            for (var x = 1; x + tree.X < _grid.ColCount; x++)
            {
                var tr = tree.Offset(x, 0);
                var bl = tree.Offset(0, x);
                var br = tree.Offset(x, x);

                if (_trees.Contains(tr) && _trees.Contains(bl) && _trees.Contains(br))
                {
                    count++;
                }
            }
        }

        return count;
    }

    protected override object SolvePartTwo()
    {
        int count = 0;
        HashSet<int> seen = [];

        foreach (var tree in _trees)
        {
            for (var x = 1; x < _grid.ColCount; x++)
            {
                var tr = tree.Offset(x, 0);
                var bl = tree.Offset(0, x);
                var br = tree.Offset(x, x);

                if (_trees.Contains(tr) && _trees.Contains(bl) && _trees.Contains(br))
                {
                    count++;
                }

                // now with rotation
                if (x > 0)
                {
                    var rot = 1;
                    while (rot < x)
                    {
                        tr = tree.Offset(x - rot, rot);
                        bl = tree.Offset(-rot, x - rot);
                        br = tree.Offset(x - rot - rot, x);

                        if (_trees.Contains(tr) && _trees.Contains(bl) && _trees.Contains(br))
                        {
                            count++;
                        }

                        rot += 1;
                    }
                }
            }
        }

        return count;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ExampleInput("""
                #...#
                .....
                .....
                .....
                #...#
                """, 1, 1),
            new ExampleInput("""
                #.###
                .##.#
                ##.##
                .#.#.
                .##.#
                """, 1, 5),
            new ExampleInput("""
                #.#.#
                .....
                #.#.#
                .....
                #.#.#
                """, 5),
            new ExampleInput("""
                #####
                #####
                #####
                #####
                #####
                """, 30, 196),
            new ExampleInput("""
                #..#..#
                .......
                .......
                #..#..#
                .......
                .......
                #..#..#
                """, 5, 6),
            new ExampleInput("""
                ..#....
                ....#..
                .#....#
                ...#...
                #....#.
                ..#....
                ....#..
                """, 0, 6),
            new ExampleInput("""
                .#...
                ....#
                .....
                #....
                ...#.
                """, partTwo: 1),
            new ExampleInput("""
                ..#..
                .....
                #...#
                .....
                ..#..
                """, partTwo: 1),
            new ExampleInput("""
                ....#..
                .......
                #......
                .......
                ......#
                .......
                ..#....
                """, partTwo: 1)
            ];
    }
}
