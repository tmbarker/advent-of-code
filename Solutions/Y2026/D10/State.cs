using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D10;

public readonly record struct State(IReadOnlySet<Vec2D> Robots, int Cost = 0)
{
    private readonly int _hash = Robots.Aggregate(0, (hash, robot) => hash ^ robot.GetHashCode());

    public State Next(IReadOnlySet<Vec2D> robots)
    {
        return new State(robots, Cost + 1);
    }

    public bool Equals(State other)
    {
        return _hash == other._hash && Robots.SetEquals(other.Robots);
    }

    public override int GetHashCode()
    {
        return _hash;
    }
}
