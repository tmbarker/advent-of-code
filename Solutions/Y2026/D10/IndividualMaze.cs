using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D10;

public sealed class IndividualMaze(Grid2D<char> grid) : Maze(grid), IMaze<IndividualMaze>
{
    public static IndividualMaze Create(Grid2D<char> grid)
    {
        return new IndividualMaze(grid);
    }

    public override int Solve()
    {
        return GetRegions().Sum(robots => Search(new State(robots)));
    }

    protected override IEnumerable<State> GetAdjacent(State state)
    {
        foreach (var robot in state.Robots)
        foreach (var to in GetOpenNeighbours(robot).Where(to => !state.Robots.Contains(to)))
        {
            yield return state.Next(state.Robots
                .Except([robot])
                .Append(to)
                .ToHashSet());
        }
    }

    protected override int Heuristic(State state)
    {
        return state.Robots.Sum(DistanceToShelter);
    }

    private IEnumerable<HashSet<Vec2D>> GetRegions()
    {
        var visited = new HashSet<Vec2D>();

        foreach (var start in Robots.Where(robot => !visited.Contains(robot)))
        {
            var region = new HashSet<Vec2D> { start };
            var queue = new Queue<Vec2D>([start]);

            while (queue.TryDequeue(out var position))
            {
                foreach (var adj in GetOpenNeighbours(position).Where(region.Add))
                {
                    queue.Enqueue(adj);
                }
            }

            visited.UnionWith(region);
            
            yield return Robots
                .Where(region.Contains)
                .ToHashSet();
        }
    }
}
