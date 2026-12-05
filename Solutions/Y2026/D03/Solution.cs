using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D03;

[PuzzleInfo("Foggy Forest", Topics.Vectors, Difficulty.Medium, favourite: true)]
public sealed class Solution : SolutionBase
{
    private const char Corner = '#';

    public override object Run(int part)
    {
        var grid = GetInputGrid();
        return part switch
        {
            1 => CountSquares(grid, rotated: false),
            2 => CountSquares(grid, rotated: true),
            _ => PuzzleNotSolvedString
        };
    }

    private static int CountSquares(Grid2D<char> grid, bool rotated)
    {
        var corners = grid.FindAll(Corner).ToList();
        var count = 0;

        foreach (var a in corners)
        foreach (var b in corners)
        {
            var edge = b - a;
            if (IsStartingEdge(edge, rotated) && IsSquare(grid, start: a, edge))
            {
                count++;
            }
        }

        return count;
    }

    private static bool IsStartingEdge(Vec2D edge, bool rotated)
    {
        return edge.X > 0 && (rotated ? edge.Y >= 0 : edge.Y == 0);
    }

    private static bool IsSquare(Grid2D<char> grid, Vec2D start, Vec2D edge)
    {
        var pos = start;
        for (var i = 0; i < 4; i++)
        {
            if (!grid.Contains(pos) || grid[pos] != Corner)
            {
                return false;
            }

            pos += edge;
            edge = Rot3D.P90Z.Transform(edge);
        }

        return pos == start;
    }
}
