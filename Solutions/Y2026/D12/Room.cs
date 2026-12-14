using Utilities.Extensions;
using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D12;

public sealed record Room(char Id, Grid2D<char> Recursive, Grid2D<char> Literal)
{
    public static Room Parse(string[] lines)
    {
        var sections = lines.ChunkByNonEmpty();
        var id = sections[0][0].Split('"')[1][0];

        return new Room(
            Id:        id,
            Recursive: sections[1].ToGrid(),
            Literal:   sections[2].ToGrid());
    }
}
