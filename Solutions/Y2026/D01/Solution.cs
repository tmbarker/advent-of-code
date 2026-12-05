namespace Solutions.Y2026.D01;

[PuzzleInfo("Dusty Shed", Topics.StringParsing, Difficulty.Easy)]
public sealed class Solution : SolutionBase
{
    public override object Run(int part)
    {
        return part switch
        {
            1 => Solve(descending: true),
            2 => Solve(descending: false),
            _ => PuzzleNotSolvedString
        };
    }

    private long Solve(bool descending)
    {
        var groups = ParseInputLines(parseFunc: long.Parse)
            .GroupBy(n => n);

        var orderedGroups = descending
            ? groups.OrderByDescending(g => g.Count())
            : groups.OrderBy(g => g.Count());

        return orderedGroups
            .Take(3)
            .Aggregate(1L, (acc, g) => acc * g.Key);
    }
}