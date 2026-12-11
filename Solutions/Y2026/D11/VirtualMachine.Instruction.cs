using Interval = Utilities.Numerics.Range<long>;

namespace Solutions.Y2026.D11;

public sealed partial class VirtualMachine
{
    public enum Operation
    {
        Add,
        Sub
    }

    public enum Condition
    {
        Always,
        LessThan,
        GreaterThan
    }

    public readonly record struct Instruction(Operation Operation, long Value, Condition Condition, long Threshold)
    {
        public IEnumerable<Interval> Apply(Interval acc)
        {
            return Split(acc).Select(Execute);
        }

        private IEnumerable<Interval> Split(Interval acc)
        {
            switch (Condition)
            {
                case Condition.Always:
                    return [acc];
                case Condition.LessThan:
                    return Cut(acc, at: Threshold);
                case Condition.GreaterThan:
                    return Cut(acc, at: Threshold + 1);
                default:
                    throw new NoSolutionException($"Unknown condition: {Condition}");
            }
        }

        private Interval Execute(Interval acc)
        {
            switch (Condition)
            {
                case Condition.LessThan    when acc.Min >= Threshold:
                case Condition.GreaterThan when acc.Max <= Threshold:
                    return acc;
            }

            switch (Operation)
            {
                case Operation.Add:
                    return new Interval(acc.Min + Value, acc.Max + Value);
                case Operation.Sub:
                    return new Interval(Value - acc.Max, Value - acc.Min);
                default:
                    throw new NoSolutionException($"Unknown operation: {Operation}");
            }
        }

        private static IEnumerable<Interval> Cut(Interval acc, long at)
        {
            if (acc.Min < at)
            {
                yield return new Interval(acc.Min, Math.Min(acc.Max, at - 1));
            }

            if (acc.Max >= at)
            {
                yield return new Interval(Math.Max(acc.Min, at), acc.Max);
            }
        }
    }
}
