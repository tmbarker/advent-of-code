using System.Text.RegularExpressions;
using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D07;

public abstract record Clue(string Name)
{
    private static readonly Regex ClueRegex = new(
        @"^(?<Name>\w+) is (?:at (?<Position>-?\d+,-?\d+)|(?<Delta>[+-]\d+,[+-]\d+) from (?<From>\w+)|between (?<A>\w+) and (?<B>\w+))$");

    private sealed record At(string Name, Vec2D Position) : Clue(Name)
    {
        //  The clue gives the position directly.
        //  Name = Position
        //
        public override Equation ToEquation() => new(
            Terms: [new Term(Name, 1)],
            Constant: Position);
    }

    private sealed record Offset(string Name, string From, Vec2D Delta) : Clue(Name)
    {
        //  Name is Delta away from From.
        //  Name = From + Delta, so Name - From = Delta
        //
        public override Equation ToEquation() => new(
            Terms: [new Term(Name, 1), new Term(From, -1)],
            Constant: Delta);
    }

    private sealed record Between(string Name, string A, string B) : Clue(Name)
    {
        //  Name is at the midpoint of A and B.
        //  Name = (A + B) / 2, so 2 * Name - A - B = 0
        //
        public override Equation ToEquation() => new(
            Terms: [new Term(Name, 2), new Term(A, -1), new Term(B, -1)],
            Constant: Vec2D.Zero);
    }

    public abstract Equation ToEquation();

    public static Clue Parse(string line)
    {
        var match = ClueRegex.Match(line);
        if (!match.Success)
        {
            throw new NoSolutionException($"Unrecognized clue: {line}");
        }

        var name = match.Groups["Name"].Value;

        if (match.Groups["Position"].Success)
        {
            return new At(name, Position: Vec2D.Parse(match.Groups["Position"].Value));
        }

        if (match.Groups["Delta"].Success)
        {
            return new Offset(name, From: match.Groups["From"].Value, Delta: Vec2D.Parse(match.Groups["Delta"].Value));
        }

        return new Between(name, A: match.Groups["A"].Value, B: match.Groups["B"].Value);
    }
}
