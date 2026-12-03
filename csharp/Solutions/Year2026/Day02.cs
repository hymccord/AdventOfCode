using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Solutions.Year2026;

internal class Day02 : ASolution
{
    const string Pattern = "roygbv";
    const int PatternLength = 6;

    public Day02() : base(02, 2026, "Fulminating Farmland", true)
    { }

    protected override object SolvePartOne()
    {
        return Robot(Input.ToCharArray());
    }

    protected override object SolvePartTwo()
    {
        var redorderedInput = Input.OrderBy(c => c switch
        {
            'r' => 1,
            'v' => 2,
            'b' => 3,
            'g' => 4,
            'y' => 5,
            'o' => 6,
            _ => throw new NotSupportedException()
        });

        return Robot(redorderedInput);
    }

    private static long Robot(IEnumerable<char> program)
    {
        long dist = 0;
        int needle = 0;

        foreach (char c in program)
        {
            if (c == Pattern[needle])
            {
                dist += 6;

                continue;
            }

            while (c != Pattern[needle])
            {
                needle = (needle + 1) % 6;
                dist++;
            }
        }

        return dist;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ExampleInput("roygbv", 11),
            new ExampleInput("vbgyor", 30),
            new ExampleInput("vvvvvv", 35),
            new ExampleInput("vrvbvg", partTwo: 33),
            new ExampleInput("groovyyoyo", partTwo: 55),
            new ExampleInput("roygbvroygbvroygbv", partTwo: 103),
            ];
    }
}
