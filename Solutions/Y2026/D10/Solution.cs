using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D10;

[PuzzleInfo("Icy Expanse", Topics.Graphs, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    public override object Run(int part)
    {
        return part switch
        {
            1 => SolveAll<IndividualMaze>(),
            2 => SolveAll<LockstepMaze>(),
            _ => PuzzleNotSolvedString
        };
    }

    private long SolveAll<TMaze>() where TMaze : Maze, IMaze<TMaze>
    {
        return ChunkInputByNonEmpty()
            .AsParallel()
            .Select(Solve<TMaze>)
            .Aggregate(1L, (acc, n) => acc * n);
    }
    
    private static long Solve<TMaze>(string[] lines) where TMaze : Maze, IMaze<TMaze>
    {
        var grid = lines.ToGrid();
        return TMaze
            .Create(grid)
            .Solve();
    }
}
