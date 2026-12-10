using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D10;

public interface IMaze<out TSelf> where TSelf : Maze
{
    static abstract TSelf Create(Grid2D<char> grid);
}

public abstract class Maze
{
    private const char Robot = '@';
    private const char Shelter = 'S';
    private const char Crystal = '#';

    protected static readonly Vec2D[] Directions = [Vec2D.Up, Vec2D.Down, Vec2D.Left, Vec2D.Right];

    private readonly Grid2D<char> _grid;
    private readonly Dictionary<Vec2D, int> _shelterDistance;

    protected Maze(Grid2D<char> grid)
    {
        _grid = grid;
        _shelterDistance = BuildShelterDistances();
        Robots = [.. grid.FindAll(Robot)];
    }

    protected Vec2D[] Robots { get; }

    public virtual int Solve()
    {
        return Search(new State(Robots.ToHashSet()));
    }

    protected abstract IEnumerable<State> GetAdjacent(State state);
    protected abstract int Heuristic(State state);

    protected int Search(State initial)
    {
        var best = new Dictionary<State, int> { [initial] = initial.Cost };
        var queue = new PriorityQueue<State, int>();
        
        queue.Enqueue(initial, Heuristic(initial));

        while (queue.TryDequeue(out var state, out _))
        {
            if (state.Cost > best[state])
            {
                continue;
            }

            if (IsResolved(state))
            {
                return state.Cost;
            }

            foreach (var adj in GetAdjacent(state))
            {
                if (best.TryGetValue(adj, out var known) && known <= adj.Cost)
                {
                    continue;
                }

                best[adj] = adj.Cost;
                queue.Enqueue(adj, adj.Cost + Heuristic(adj));
            }
        }

        throw new NoSolutionException();
    }

    protected bool IsOpen(Vec2D position)
    {
        return _grid.Contains(position) && _grid[position] != Crystal;
    }

    protected IEnumerable<Vec2D> GetOpenNeighbours(Vec2D position)
    {
        return Directions
            .Select(dir => position + dir)
            .Where(IsOpen);
    }

    protected int DistanceToShelter(Vec2D position)
    {
        return _shelterDistance[position];
    }

    private bool IsResolved(State state)
    {
        return state.Robots.All(robot => _grid[robot] == Shelter);
    }

    private Dictionary<Vec2D, int> BuildShelterDistances()
    {
        var distances = _grid.FindAll(Shelter).ToDictionary(shelter => shelter, _ => 0);
        var queue = new Queue<Vec2D>(distances.Keys);

        while (queue.TryDequeue(out var position))
        {
            var next = distances[position] + 1;
            foreach (var adj in GetOpenNeighbours(position).Where(adj => distances.TryAdd(adj, next)))
            {
                queue.Enqueue(adj);
            }
        }

        return distances;
    }
}
