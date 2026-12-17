using System.Text;

namespace AdventOfCode.Solutions.Year2026;

internal class Day08 : ASolution
{
    private string _seed;
    private int _start;
    private int _len;

    public Day08() : base(8, 2026, "", true)
    { }

    protected override void Preprocess()
    {
        _seed = InputByNewLine[0].SplitInTwo(' ').Item2;
        _start = int.Parse(InputByNewLine[1].SplitInTwo(':').Item2);
        _len = int.Parse(InputByNewLine[2].SplitInTwo(':').Item2);
    }

    protected override object SolvePartOne()
    {
        return Anticrypt(_seed, _start, _len);
    }

    protected override object SolvePartTwo()
    {
        long index = 100_000_000_000_000 + _start;

        return Anticrypt(_seed, index, _len);
    }

    private static string Anticrypt(string seed, long start, long len)
    {
        Dictionary<long, char> indexCache = [];
        for (int i = 0; i < seed.Length; i++)
        {
            indexCache[i] = seed[i];
        }

        ExpandCache(seed.Length, start, len, indexCache);

        var sb = new StringBuilder();
        for (long i = start - 1; i < (start + len - 1); i++)
        {
            sb.Append(indexCache[i]);
        }

        return sb.ToString();
    }


    private static void ExpandCache(int seedLength, long index, long len, Dictionary<long, char> indexCache)
    {
        long desiredStartIndex = index - 1;
        long desiredEndIndex = desiredStartIndex + len - 1;

        bool cacheGood = true;

        if ((index + len) > seedLength)
        {
            for (long i = desiredStartIndex; i <= desiredEndIndex && cacheGood; i++)
            {
                cacheGood = indexCache.ContainsKey(i);
            }

            if (cacheGood)
            {
                DoCryptRound(seedLength, index, indexCache);
                return;
            }

            long startRound = Math.Max(0, (long)Math.Sqrt((desiredStartIndex - (seedLength - 1)) * 2));
            long endRound = Math.Max(0, (long)Math.Ceiling(Math.Sqrt((desiredEndIndex - (seedLength - 1)) * 2)));

            for (long i = startRound; i <= endRound; i++)
            {
                ExpandCache(seedLength, i, i, indexCache);
            }

            DoCryptRound(seedLength, index, indexCache, maxRounds: len);
        }
        else
        {
            DoCryptRound(seedLength, index, indexCache);
        }


        void DoCryptRound(int seedLength, long round, Dictionary<long, char> cache, long? maxRounds = null)
        {
            maxRounds ??= round;
            var offset = seedLength + round * (round - 1) / 2;

            for (long i = 1; i <= round && i <= maxRounds; i++)
            {
                var sourceIndex = round + i - 2;
                var destIndex = offset + round - i;
                cache[destIndex] = cache[sourceIndex];
            }
        }
    }

    protected override IEnumerable<ExampleInput> LoadExampleInput()
    {
        return [
            new ("""
                Seed: abcde
                Password start: 60
                Password length: 8
                """, "dceacbed")
            ];
    }
}
