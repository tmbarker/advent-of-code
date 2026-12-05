namespace Solutions.Y2026.D04;

[PuzzleInfo("Perilous Pier", Topics.StringParsing, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    private const char Wildcard = '?';
    private const string Lexicon = "roygbv";

    public override object Run(int part)
    {
        var barcodes = GetInputLines();
        return part switch
        {
            1 => barcodes.Sum(Search),
            2 => Search(barcode: string.Concat(barcodes)),
            _ => PuzzleNotSolvedString
        };
    }

    private static int Search(string barcode)
    {
        var buffer = new char[barcode.Length];
        for (var length = 1; length <= barcode.Length; length++)
        {
            if (TryBuildInstruction(barcode, instruction: buffer.AsSpan(start: 0, length)))
            {
                return length;
            }
        }

        throw new NoSolutionException("No valid instruction found.");
    }

    private static bool TryBuildInstruction(ReadOnlySpan<char> barcode, Span<char> instruction)
    {
        for (var index = 0; index < instruction.Length; index++)
        {
            var nextSymbol = barcode[index];
            var candidates = nextSymbol == Wildcard
                ? Lexicon.AsSpan()
                : barcode.Slice(start: index, length: 1);

            if (!TryAppend(barcode, instruction, index, candidates))
            {
                return false;
            }
        }

        return true;
    }

    private static bool TryAppend(ReadOnlySpan<char> barcode, Span<char> instruction, int index,
        ReadOnlySpan<char> candidates)
    {
        foreach (var candidate in candidates)
        {
            if (IsCongruent(barcode, index, period: instruction.Length, candidate))
            {
                instruction[index] = candidate;
                return true;
            }
        }

        return false;
    }

    private static bool IsCongruent(ReadOnlySpan<char> barcode, int index, int period, char symbol)
    {
        for (var i = index; i < barcode.Length; i += period)
        {
            if (barcode[i] != Wildcard && barcode[i] != symbol)
            {
                return false;
            }
        }

        return true;
    }
}
