using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D10;

public sealed class LockstepMaze(Grid2D<char> grid) : Maze(grid), IMaze<LockstepMaze>
{
    public static LockstepMaze Create(Grid2D<char> grid)
    {
        return new LockstepMaze(grid);
    }

    protected override IEnumerable<State> GetAdjacent(State state)
    {
        foreach (var dir in Directions)
        {
            var occupied = state.Robots.ToHashSet();
            var moved = false;

            foreach (var robot in state.Robots.OrderByDescending(robot => robot.X * dir.X + robot.Y * dir.Y))
            {
                var to = robot + dir;
                if (!IsOpen(to) || occupied.Contains(to))
                {
                    continue;
                }

                occupied.Remove(robot);
                occupied.Add(to);
                moved = true;
            }

            if (moved)
            {
                yield return state.Next(occupied);
            }
        }
    }

    protected override int Heuristic(State state)
    {
        return state.Robots.Max(DistanceToShelter);
    }
}
