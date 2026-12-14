namespace Solutions.Y2026.D12;

[PuzzleInfo("Unfathomable Workshop", Topics.Graphs|Topics.Recursion, Difficulty.Hard)]
public sealed class Solution : SolutionBase
{
    private const char StartRoom = 'T';
    private const int RecursiveDepth = 8 + 1;

    public override int Parts => 1;

    public override object Run(int part)
    {
        var input = GetInputLines();
        var schematic = Schematic.Parse(input);

        return schematic.GetDistance(StartRoom, RecursiveDepth, from: Door.West, to: Door.East);
    }
}