using Utilities.Geometry.Euclidean;
using Utilities.Numerics;

namespace Solutions.Y2026.D07;

[PuzzleInfo("Lava Flows", Topics.Math, Difficulty.Hard)]
public sealed class Solution : SolutionBase
{
    private const double Epsilon = 1e-9;

    public override object Run(int part)
    {
        var clues = ParseClues();
        var positions = SolveLinear(clues);

        return part switch
        {
            1 => Format(positions, target: "SHOVEL"),
            2 => Format(positions, target: "X"),
            _ => PuzzleNotSolvedString
        };
    }

    private List<Clue> ParseClues()
    {
        return GetInputLines()
            .Select(Clue.Parse)
            .ToList();
    }

    private static Dictionary<string, Vec2D> SolveLinear(List<Clue> clues)
    {
        var equations = clues
            .Select(clue => clue.ToEquation())
            .ToList();
        var columns = equations
            .SelectMany(equation => equation.Terms)
            .Select(term => term.Name)
            .Distinct()
            .Index()
            .ToDictionary(pair => pair.Item, pair => pair.Index);

        var mx = BuildMatrix(equations, columns, axis: v => v.X);
        var my = BuildMatrix(equations, columns, axis: v => v.Y);
        var xs = LinearSolver.SolveDetermined(mx, Epsilon);
        var ys = LinearSolver.SolveDetermined(my, Epsilon);

        return columns
            .Where(column => xs.ContainsKey(column.Value) && ys.ContainsKey(column.Value))
            .ToDictionary(
                column => column.Key,
                column => new Vec2D(
                    X: (int)Math.Round(xs[column.Value]),
                    Y: (int)Math.Round(ys[column.Value])));
    }

    private static double[,] BuildMatrix(List<Equation> equations, Dictionary<string, int> columns, Func<Vec2D, int> axis)
    {
        var constantColumn = columns.Count;
        var matrix = new double[equations.Count, constantColumn + 1];

        foreach (var (row, equation) in equations.Index())
        {
            foreach (var term in equation.Terms)
            {
                matrix[row, columns[term.Name]] = term.Coefficient;
            }

            matrix[row, constantColumn] = axis(equation.Constant);
        }

        return matrix;
    }

    private static string Format(Dictionary<string, Vec2D> positions, string target)
    {
        return positions.TryGetValue(target, out var position)
            ? $"{position.X},{position.Y}"
            : throw new NoSolutionException($"{target} could not be located");
    }
}
