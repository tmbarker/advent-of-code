using Utilities.Extensions;
using Utilities.Geometry.Euclidean;
using Utilities.Graph;

namespace Solutions.Y2026.D06;

[PuzzleInfo("Obscured Airfield", Topics.Graphs|Topics.Vectors, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    private const int Anchor = 1;
    private const int AlongU = 2;
    private const int AlongV = 3;

    private static readonly Dictionary<int, Vec2D> KnownPositions = new()
    {
        [Anchor] = new Vec2D(47, 30),
        [AlongU] = new Vec2D(29, 59),
        [AlongV] = new Vec2D(56, 35)
    };

    public override object Run(int part)
    {
        var graph = ParseGraph();
        var grid = BuildGrid(graph);

        return part switch
        {
            1 => grid[grid.Width / 2, grid.Height / 2],
            2 => FindPosition(grid, node: 2026),
            _ => PuzzleNotSolvedString
        };
    }

    private DirectedGraph<int> ParseGraph()
    {
        var graph = new DirectedGraph<int>();

        foreach (var line in GetInputLines())
        {
            var ids = line.Split('-');
            var source = int.Parse(ids[0]);

            foreach (var sink in ids[^1].ParseInts())
            {
                graph.AddEdge(source, sink);
                graph.AddEdge(sink, source);
            }
        }

        return graph;
    }

    private static Grid2D<int> BuildGrid(DirectedGraph<int> graph)
    {
        var adjacency = graph.Outgoing;
        var corners = adjacency.Keys
            .Where(node => adjacency[node].Count == 2)
            .ToList();

        var fromOrigin = GraphHelper.DijkstraUnweighted(corners[0], adjacency);
        var span = corners.Skip(1).Min(corner => fromOrigin[corner]);
        var fromNeighborCorner = GraphHelper.DijkstraUnweighted(corners.First(c => fromOrigin[c] == span), adjacency);

        var grid = Grid2D<int>.WithDimensions(rows: span + 1, cols: span + 1);
        foreach (var node in adjacency.Keys)
        {
            var x = (fromOrigin[node] - fromNeighborCorner[node] + span) / 2;
            var y = (fromOrigin[node] + fromNeighborCorner[node] - span) / 2;
            grid[x, y] = node;
        }

        return grid;
    }

    private static string FindPosition(Grid2D<int> grid, int node)
    {
        var anchor = grid.Find(Anchor);
        var uBasis = grid.Find(AlongU) - anchor;
        var vBasis = grid.Find(AlongV) - anchor;
        var target = grid.Find(node) - anchor;

        var uSpan = KnownPositions[AlongU] - KnownPositions[Anchor];
        var vSpan = KnownPositions[AlongV] - KnownPositions[Anchor];
        
        var weighted = Cross(target, vBasis) * uSpan + Cross(uBasis, target) * vSpan;
        var position = KnownPositions[Anchor] + weighted / Cross(uBasis, vBasis);

        return $"{position.X},{position.Y}";
    }

    private static int Cross(Vec2D a, Vec2D b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
}
