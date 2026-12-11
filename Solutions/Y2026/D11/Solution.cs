using Interval = Utilities.Numerics.Range<long>;

namespace Solutions.Y2026.D11;

[PuzzleInfo("Sprawling Warehouse", Topics.Simulation, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    public override object Run(int part)
    {
        var input = GetInputLines();
        var vm = VirtualMachine.Parse(input);

        return part switch
        {
            1 => vm.Run(seeds: Interval.Single(2026)).Acc,
            2 => vm.Run(seeds: vm.CandidateSeeds(acc: 2026)).CountSeedsReaching(acc: 2026),
            _ => PuzzleNotSolvedString
        };
    }
}