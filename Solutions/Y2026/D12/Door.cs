using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D12;

public sealed record Door(Vec2D Direction)
{
    public static readonly Door North = new(Vec2D.Up);
    public static readonly Door South = new(Vec2D.Down);
    public static readonly Door West  = new(Vec2D.Left);
    public static readonly Door East  = new(Vec2D.Right);

    public static readonly Door[] All = [North, South, West, East];

    public Door Opposite() => new(-1 * Direction);

    public Vec2D PositionIn<T>(Grid2D<T> grid)
    {
        var mid = grid.Width / 2;
        return new Vec2D(X: mid, Y: mid) + mid * Direction;
    }
}
