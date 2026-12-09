using Utilities.Collections;
using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D09;

public sealed class CircuitBoard
{
    private const char Obstruction = '#';

    private static readonly Dictionary<char, int> TraceTimes = new()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13
    };

    private static readonly Dictionary<char, HashSet<Vec2D>> TraceAdjacencies = new()
    {
        ['|'] = [Vec2D.Up,   Vec2D.Down],
        ['-'] = [Vec2D.Left, Vec2D.Right],
        ['F'] = [Vec2D.Down, Vec2D.Right],
        ['7'] = [Vec2D.Down, Vec2D.Left],
        ['L'] = [Vec2D.Up,   Vec2D.Right],
        ['J'] = [Vec2D.Up,   Vec2D.Left]
    };

    private readonly Grid2D<char> _grid;
    private readonly Dictionary<Vec2D, HashSet<Vec2D>> _connected = new();
    private readonly Dictionary<Vec2D, HashSet<Vec2D>> _undecided = new();
    private readonly DisjointSet<Vec2D> _segments = new();
    private readonly Queue<Vec2D> _pending = new();

    public CircuitBoard(Grid2D<char> grid)
    {
        _grid = grid;

        foreach (var pos in grid.Where(IsOpen))
        {
            _connected[pos] = [];
            _undecided[pos] = pos
                .GetAdjacentSet(Metric.Taxicab)
                .Where(IsOpen)
                .ToHashSet();

            _segments.MakeSet(pos);
            _pending.Enqueue(pos);
        }

        foreach (var pos in _undecided.Keys)
        {
            if (TraceAdjacencies.TryGetValue(grid[pos], out var directions))
            {
                var traced = directions
                    .Select(dir => pos + dir)
                    .ToHashSet();

                DecideConnections(pos, connect: traced.Contains);
            }
        }
    }

    public void Repair(bool singleLoop)
    {
        do
        {
            while (_pending.TryDequeue(out var pos))
            {
                ApplyConnectionRules(pos);
            }

            if (singleLoop)
            {
                foreach (var pos in _connected.Keys)
                {
                    PreventMultipleLoops(pos);
                }
            }
        } while (_pending.Count > 0);
    }

    public long GetCost()
    {
        return _connected.Keys
            .Where(pos => _connected[pos].Count == 2)
            .Sum(pos => TraceTimes[TraceAt(pos)] * GetCostFactor(pos));
    }

    private long GetCostFactor(Vec2D pos)
    {
        var fromTop = _grid.Height - 1 - pos.Y;
        var fromLeft = pos.X;

        return 1L + fromTop + 1000L * fromLeft;
    }

    private void ApplyConnectionRules(Vec2D pos)
    {
        var connected = _connected[pos].Count;
        var undecided = _undecided[pos].Count;

        if (connected == 2)
        {
            DecideConnections(pos, connect: _ => false);
        }
        else if (connected + undecided <= 2)
        {
            DecideConnections(pos, connect: _ => true);
        }
    }

    private void PreventMultipleLoops(Vec2D pos)
    {
        if (_segments.ComponentsCount == 1)
        {
            return;
        }

        foreach (var adj in _undecided[pos].Where(adj => InSameSegment(pos, adj)))
        {
            DecideConnection(pos, adj, connect: false);
        }
    }

    private bool InSameSegment(Vec2D a, Vec2D b)
    {
        return _segments.FindSet(a) == _segments.FindSet(b);
    }

    private bool IsOpen(Vec2D pos)
    {
        return _grid.Contains(pos) && _grid[pos] != Obstruction;
    }

    private char TraceAt(Vec2D pos)
    {
        var connections = _connected[pos]
            .Select(adj => adj - pos)
            .ToHashSet();
        
        return TraceAdjacencies
            .First(trace => trace.Value.SetEquals(connections)).Key;
    }

    private void DecideConnections(Vec2D pos, Func<Vec2D, bool> connect)
    {
        foreach (var adj in _undecided[pos])
        {
            DecideConnection(pos, adj, connect(adj));
        }
    }

    private void DecideConnection(Vec2D a, Vec2D b, bool connect)
    {
        _undecided[a].Remove(b);
        _undecided[b].Remove(a);

        if (connect)
        {
            _connected[a].Add(b);
            _connected[b].Add(a);
            _segments.Union(a, b);
        }

        _pending.Enqueue(a);
        _pending.Enqueue(b);
    }
}
