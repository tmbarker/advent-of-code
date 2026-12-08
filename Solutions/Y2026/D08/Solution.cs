using Utilities.Extensions;

namespace Solutions.Y2026.D08;

[PuzzleInfo("Word Pass", Topics.Simulation, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    private const long Offset = 100_000_000_000_000L;

    public override object Run(int part)
    {
        var input = GetInputLines();
        var seed = input[0].Split(' ')[^1];
        var start = input[1].ParseLong();
        var length = input[2].ParseInt();

        return part switch
        {
            1 => Password(seed, start, length),
            2 => Password(seed, start + Offset, length),
            _ => PuzzleNotSolvedString
        };
    }

    private static string Password(string seed, long start, int length)
    {
        return new string(Enumerable.Range(0, length)
            .Select(offset => CharAt(seed, index: start - 1 + offset))
            .ToArray());
    }

    private static char CharAt(string seed, long index)
    {
        while (index >= seed.Length)
        {
            var offset = index - seed.Length;
            var root = FloorTriangularRoot(offset);
            var step = root + 1;
            var within = offset - TriangularNumber(root);
            index = 2 * step - 2 - within;
        }

        return seed[(int)index];
    }

    private static long TriangularNumber(long n)
    {
        return n * (n + 1) / 2;
    }

    private static long FloorTriangularRoot(long value)
    {
        var low = 0L;
        var high = 1L;

        while (TriangularNumber(high) <= value)
        {
            low = high;
            high *= 2;
        }

        while (high - low > 1)
        {
            var mid = low + (high - low) / 2;
            if (TriangularNumber(mid) <= value)
            {
                low = mid;
            }
            else
            {
                high = mid;
            }
        }

        return low;
    }
}
