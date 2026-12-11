using System.Text.RegularExpressions;
using Interval = Utilities.Numerics.Range<long>;
using Memo = Utilities.Collections.DefaultDict<Utilities.Numerics.Range<long>, long>;

namespace Solutions.Y2026.D11;

public sealed partial class VirtualMachine(IReadOnlyList<VirtualMachine.Instruction> instructions)
{
    private static readonly Regex InstructionRegex = new(
        @"^acc = (?:acc \+ (?<Add>-?\d+)|(?<Sub>-?\d+) - acc)(?: if acc (?<Cmp>[<>]) (?<Threshold>-?\d+))?$");

    private IReadOnlyList<Instruction> Instructions { get; } = instructions;

    public Outcome Run(Interval seeds)
    {
        var memo = Instructions.Aggregate(
            seed: new Memo(defaultValue: 0L) { [seeds] = 1L },
            func: Step);

        return new Outcome(memo);
    }

    public Interval CandidateSeeds(long acc)
    {
        var reach = Math.Abs(acc);

        foreach (var instruction in Instructions)
        {
            reach += Math.Abs(instruction.Value);
        }

        return new Interval(-reach, reach);
    }

    private static Memo Step(Memo memo, Instruction instruction)
    {
        var next = new Memo(defaultValue: 0L);

        foreach (var (interval, count) in memo)
        foreach (var output in instruction.Apply(interval))
        {
            next[output] += count;
        }

        return next;
    }

    public static VirtualMachine Parse(string[] input)
    {
        return new VirtualMachine(input
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(ParseInstruction)
            .ToList());
    }

    private static Instruction ParseInstruction(string line)
    {
        var match = InstructionRegex.Match(line.Trim());
        if (!match.Success)
        {
            throw new NoSolutionException($"Unrecognized instruction: {line}");
        }

        var (operation, value) = match.Groups["Add"].Success
            ? (Operation.Add, long.Parse(match.Groups["Add"].ValueSpan))
            : (Operation.Sub, long.Parse(match.Groups["Sub"].ValueSpan));

        var (condition, threshold) = match.Groups["Cmp"].Value switch
        {
            "<" => (Condition.LessThan,    long.Parse(match.Groups["Threshold"].ValueSpan)),
            ">" => (Condition.GreaterThan, long.Parse(match.Groups["Threshold"].ValueSpan)),
            _   => (Condition.Always,      0L)
        };

        return new Instruction(operation, value, condition, threshold);
    }
}
