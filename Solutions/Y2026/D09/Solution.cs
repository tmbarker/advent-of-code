namespace Solutions.Y2026.D09;

[PuzzleInfo("Peaceful Parlor", Topics.Vectors, Difficulty.Medium, favourite: true)]
public sealed class Solution : SolutionBase
{
    public override object Run(int part)
    {
        return part switch
        {
            1 => GetRepairedCost(singleLoop: false),
            2 => GetRepairedCost(singleLoop: true),
            _ => PuzzleNotSolvedString
        };
    }

    private long GetRepairedCost(bool singleLoop)
    {
        var board = new CircuitBoard(GetInputGrid());
        board.Repair(singleLoop);
        return board.GetCost();
    }
}
