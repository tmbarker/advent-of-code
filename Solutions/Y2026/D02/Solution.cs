using Utilities.Extensions;

namespace Solutions.Y2026.D02;

[PuzzleInfo("Fulminating Farmland", Topics.StringParsing, Difficulty.Medium, favourite: true)]
public sealed class Solution : SolutionBase
{
    private const string Track = "roygbv";

    public override object Run(int part)
    {
        var program = GetInputText();
        return part switch
        {
            1 => GetNominalDistance(program),
            2 => GetMaximumDistance(program),
            _ => PuzzleNotSolvedString
        };
    }

    private static int GetNominalDistance(string program)
    {
        return program
            .Prepend(Track[0])
            .Zip(program, GetDistance)
            .Sum();
    }

    private static int GetMaximumDistance(string program)
    {
        var remaining = program.CountBy(c => c).ToDictionary();
        var position = Track[0];
        var distance = 0;

        while (remaining.Count != 0)
        {
            var next = remaining.Keys.MaxBy(c => GetDistance(position, c));
            distance += GetDistance(position, next);
            position = next;

            if (--remaining[next] == 0)
            {
                remaining.Remove(next);
            }
        }

        return distance;
    }

    private static int GetDistance(char from, char to)
    {
        return (Track.IndexOf(to) - Track.IndexOf(from) - 1).Modulo(Track.Length) + 1;
    }
}
