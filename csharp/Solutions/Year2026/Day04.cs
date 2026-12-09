namespace AdventOfCode.Solutions.Year2026;

internal class Day04 : ASolution
{
    const string ValidChars = "roygbv";

    public Day04() : base(04, 2026, "Perilous Pier", true)
    { }

    protected override object SolvePartOne()
    {
        int numInstructions = 0;
        // valid: roygbv

        foreach (var barcode in InputByNewLine)
        {
            int len = 1;
            while (len < barcode.Length + 1)
            {
                string slice = barcode[0..len];
                //int numWildCards = slice.Count(c => c == '?');
                // set first letter as pattern
                // if ? - change to r
                // slide match? 
                var combinations = GetSliceCombinations(slice.ToCharArray());
                var patterns = combinations.Select(arr => new string(arr)).ToArray();

                foreach (var pattern in patterns)
                {
                    if (SlideMatch(pattern, barcode))
                    {
                        numInstructions += len;
                        len = int.MaxValue - 1;
                        break;
                    }
                }

                len++;
                    // yes? count++
                    // no
                        // increase letter
                        // 
            }
        }

        return numInstructions;
    }

    protected override object SolvePartTwo()
    {
        var veryLongString = string.Join("", InputByNewLine);

        for (int chunkSize = 1; chunkSize < veryLongString.Length; chunkSize++)
        {
            bool valid = true;
            for (int col = 0; col < chunkSize && valid; col++)
            {
                char limitingInstruction = '?';
                int numRows = veryLongString.Length / chunkSize;
                for (int row = 0; row < numRows; row++)
                {
                    var index = row * chunkSize + col;
                    if (index > veryLongString.Length)
                    {
                        continue;
                    }

                    char currentInstruction = veryLongString[index];
                    if (currentInstruction == '?')
                    {
                        continue;
                    }
                    else if (limitingInstruction == '?')
                    {
                        limitingInstruction = currentInstruction;
                    }
                    else if (limitingInstruction != currentInstruction)
                    {
                        valid = false;
                        break;
                    }
                }
            }

            if (valid)
            {
                return chunkSize;
            }
        }

        return null;

#pragma warning disable 0162
        // original linq code
        for (int i = 1; i < veryLongString.Length; i++)
        {
            for (int index = 0; index < veryLongString.Length; index++)
            {
                char currentLetter = veryLongString[index];
            }

            var chunks = veryLongString.Chunk(i);

            bool valid = true;
            for (int j = 0; j < i && valid; j++)
            {
                valid &= chunks
                    .Where(arr => arr.Length > j)
                    .Select(arr => arr[j])
                    .Where(c => c != '?')
                    .ToHashSet()
                    .Count <= 1;
            }

            if (valid)
            {
                return i;
            }
        }

        return null;
#pragma warning restore
    }

    private static List<char[]> GetSliceCombinations(char[] slice)
    {
        if (slice.Length == 0)
        {
            return [[]];
        }

        List<char[]> ret = [];
        if (slice[0] == '?')
        {
            foreach (var ch in ValidChars)
            {
                foreach (var x in GetSliceCombinations(slice[1..]))
                {
                    ret.Add([ch, .. x]);
                }
            }
        }
        else
        {
            foreach (var x in GetSliceCombinations(slice[1..]))
            {
                ret.Add([slice[0], .. x]);
            }
        }

        return ret;
    }

    private static bool SlideMatch(string pattern, string input)
    {
        int startIndex = 0;

        bool valid = true;
        while (valid && startIndex < input.Length)
        {
            for (int i = 0; i < pattern.Length && (startIndex + i) < input.Length && valid; i++)
            {
                if (input[startIndex + i] == '?') continue;
                valid &= pattern[i] == input[startIndex + i];
            }

            startIndex += pattern.Length;
        }

        return valid;
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ("rbgrbgrbgr", 3),
            new ("?rv", 2),
            new ("o?v???y", 5),
            new ("??bg?v??", 4),
            new ("??b?????", 1),
            new ("???", 1),
            new ("?rr", 1),
            new ("???ro?o", 2),
            new ("???rr?", 1),
            new ("??b?bb", 1),
            new ("b?o?y??y", 3),
            new ("roygbv", 6),
            new("""
                rro??
                ?g
                ?g???
                ??r?????
                ??g?
                ??
                yy?v?o
                ???v
                b?g??
                ?y??v?or
                ????r?o
                ??
                ?????
                ?r??v?r
                """, partTwo: 16)
            ];
    }
}
