using System.Text.RegularExpressions;

namespace Solutions.Y2026.D05;

public sealed class Microwave(IReadOnlyList<Microwave.Button> buttons)
{
    private static readonly Regex ButtonRegex = 
        new(@"\[(?:(?<Op>oct|bksp)|(?<Op>[*/]?)(?<A>\d+)(?:(?<Op>->)(?<B>\d))?)\]");
    
    public readonly record struct Button(Function Function, int A, int B);
    
    public enum Function
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }

    public IReadOnlyList<Button> Buttons { get; } = buttons;

    public static Microwave Parse(string input)
    {
        return new Microwave(ButtonRegex
            .Matches(input)
            .Select(ParseButton)
            .ToList());
    }

    public static long Evaluate(Button button, long display)
    {
        return button.Function switch{
            Function.Append    => Append(display, button.A),
            Function.Multiply  => display * button.A,
            Function.Divide    => display / button.A,
            Function.Replace   => Redigit(display, radix: 10, from: button.A, to: button.B),
            Function.Octal     => Redigit(display, radix: 8),
            Function.Backspace => display / 10,
            _ => throw new NoSolutionException($"Unknown function: {button.Function}")
        };
    }

    private static Button ParseButton(Match match)
    {
        int.TryParse(match.Groups["A"].ValueSpan, out var a);
        int.TryParse(match.Groups["B"].ValueSpan, out var b);
        
        var function = match.Groups["Op"].Value switch
        {
            ""     => Function.Append,
            "*"    => Function.Multiply,
            "/"    => Function.Divide,
            "->"   => Function.Replace,
            "oct"  => Function.Octal,
            "bksp" => Function.Backspace,
            _ => throw new NoSolutionException($"Unknown button: {match.Value}")
        };

        return new Button(function, a, b);
    }

    private static long Append(long display, int value)
    {
        var shift = 10L;
        
        while (shift <= value)
        {
            shift *= 10L;
        }

        return display == 0L 
            ? value 
            : display * shift + value;
    }

    private static long Redigit(long value, int radix, int from = -1, int to = -1)
    {
        var result = 0L;
        var place = 1L;

        do
        {
            var digit = value % radix;
            result += (digit == from ? to : digit) * place;
            value /= radix;
            place *= 10L;
        } while (value > 0L);

        return result;
    }
}
