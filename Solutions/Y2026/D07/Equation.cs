using Utilities.Geometry.Euclidean;

namespace Solutions.Y2026.D07;

public readonly record struct Term(string Name, int Coefficient);
public readonly record struct Equation(Term[] Terms, Vec2D Constant);
