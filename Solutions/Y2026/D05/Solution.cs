namespace Solutions.Y2026.D05;

[PuzzleInfo("Rhythmic Factory", Topics.Simulation, Difficulty.Medium)]
public sealed class Solution : SolutionBase
{
    private const long Start = 0L;
    private const long MaxValue = 9999L;
    
    private readonly record struct State(long Display, int PressCount);
    
    public override object Run(int part)
    {
        var input = GetInputText();
        var microwave = Microwave.Parse(input);
        
        return part switch
        {
            1 => SumDisplayValues(microwave, pressLimit: 3),
            2 => SumDisplayValues(microwave, pressLimit: null),
            _ => PuzzleNotSolvedString
        };
    }
    
    private static long SumDisplayValues(Microwave microwave, long? pressLimit = null)
    {
        var initial = new State(Display: Start, PressCount: 0);
        var queue = new Queue<State>([initial]);
        var seen = new HashSet<long>([Start]);

        while (queue.Count != 0)
        {
            var state = queue.Dequeue();
            if (pressLimit.HasValue && state.PressCount == pressLimit.Value)
            {
                continue;
            }
            
            foreach (var button in microwave.Buttons)
            {
                var display = Microwave.Evaluate(button, state.Display);
                if (display <= MaxValue && seen.Add(display))
                {
                    queue.Enqueue(new State(display, state.PressCount + 1));
                }
            }
        }
        
        return seen.Sum();
    }
}