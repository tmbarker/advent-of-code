using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D12;

using DoorDistances = Dictionary<(Door From, Door To), long>;

public sealed class Schematic
{
    private const char Open = '.';
    private const long StepBetweenCells = 1;

    private static readonly DoorDistances OpenCell = Door.All
        .SelectMany(_ => Door.All, (from, to) => (from, to))
        .ToDictionary(doors => doors, _ => 0L);

    private static readonly DoorDistances WallCell = new();

    private readonly record struct CellDoor(Vec2D Cell, Door Door);

    private readonly IReadOnlyDictionary<char, Room> _rooms;
    private readonly Dictionary<(char RoomId, int Depth), DoorDistances> _cache = new();

    private Schematic(IReadOnlyDictionary<char, Room> rooms)
    {
        _rooms = rooms;
    }

    public static Schematic Parse(string[] lines)
    {
        var starts = lines
            .Index()
            .Where(pair => pair.Item.StartsWith("Room"))
            .Select(pair => pair.Index)
            .Append(lines.Length)
            .ToArray();

        var rooms = starts
            .Zip(starts.Skip(1), (start, end) => Room.Parse(lines[start..end]))
            .ToDictionary(room => room.Id);

        return new Schematic(rooms);
    }

    public long GetDistance(char roomId, int depth, Door from, Door to)
    {
        return GetDoorDistances(roomId, depth)[(from, to)];
    }

    private DoorDistances GetDoorDistances(char roomId, int depth)
    {
        if (_cache.TryGetValue((roomId, depth), out var cached))
        {
            return cached;
        }

        var room = _rooms[roomId];
        var distances = depth == 0
            ? MeasureDoorDistances(room.Literal, cell => cell == Open ? OpenCell : WallCell)
            : MeasureDoorDistances(room.Recursive, cell => GetDoorDistances(cell, depth - 1));

        _cache[(roomId, depth)] = distances;
        return distances;
    }

    private static DoorDistances MeasureDoorDistances(Grid2D<char> grid,
        Func<char, DoorDistances> getCellDistances)
    {
        var cellDistances = grid.ToDictionary(
            keySelector: pos => pos,
            elementSelector: pos => getCellDistances(grid[pos]));

        var distances = new DoorDistances();
        foreach (var from in Door.All)
        {
            var start = new CellDoor(from.PositionIn(grid), from);
            var reached = GetDistancesFrom(start, cellDistances);

            foreach (var to in Door.All)
            {
                var end = new CellDoor(to.PositionIn(grid), to);
                if (reached.TryGetValue(end, out var distance))
                {
                    distances[(from, to)] = distance;
                }
            }
        }

        return distances;
    }

    private static Dictionary<CellDoor, long> GetDistancesFrom(CellDoor start,
        Dictionary<Vec2D, DoorDistances> cellDistances)
    {
        var distances = new Dictionary<CellDoor, long> { [start] = 0 };
        var heap = new PriorityQueue<CellDoor, long>(items: [(start, 0)]);

        while (heap.TryDequeue(out var current, out var distance))
        {
            if (distance > distances[current])
            {
                continue;
            }

            foreach (var (next, cost) in GetNextCellDoors(current, cellDistances))
            {
                var nextDistance = distance + cost;
                if (!distances.TryGetValue(next, out var known) || nextDistance < known)
                {
                    distances[next] = nextDistance;
                    heap.Enqueue(next, nextDistance);
                }
            }
        }

        return distances;
    }

    private static IEnumerable<(CellDoor Next, long Cost)> GetNextCellDoors(CellDoor current,
        Dictionary<Vec2D, DoorDistances> cellDistances)
    {
        var currentCell = cellDistances[current.Cell];
        foreach (var other in Door.All)
        {
            if (other != current.Door && currentCell.TryGetValue((current.Door, other), out var cost))
            {
                yield return (current with { Door = other }, cost);
            }
        }

        var neighbour = current.Cell + current.Door.Direction;
        if (cellDistances.ContainsKey(neighbour))
        {
            var entrance = new CellDoor(neighbour, current.Door.Opposite());
            yield return (entrance, StepBetweenCells);
        }
    }
}
