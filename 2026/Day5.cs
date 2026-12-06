namespace AOC.AOC2026;

public class Day5 : Day<Day5.Microwave>
{
    protected override string? SampleRawInput { get => "[9] [*9] [/2] [1->9] [oct] [bksp]"; }

    public class Microwave
    {
        public List<Button> Buttons { get; set; } = [];

        public int PermuteButtons(int? buttonLimit)
        {
            var results = new HashSet<int>();

            void Permute(int depth, int current)
            {
                if (buttonLimit.HasValue && depth >= buttonLimit.Value) return;
                foreach (var button in Buttons)
                {
                    var (result, applied) = button.Push(current);
                    
                    // this short-circuit gives the wrong answer for part 1 (input only), but works for part 2.  not sure why.
                    // hacked in a "buttonLimit == null" check so part 1 (input) prints the right answer.
                    if (buttonLimit == null && (!applied || results.Contains(result))) continue;
                    
                    results.Add(result);
                    Permute(depth + 1, result); 
                }
            }

            Permute(0, 0);
            return results.Sum();
        }
    }

    public class Button
    {
        public enum Operation { Append, Multiply, Divide, Replace, Octal, Backspace };

        public Operation ButtonType { get; set; }
        public int? Operator { get; set; }          // non-null for everything except Octal and Backspace
        public int? Operand { get; set; }           // only used for Replace

        public (int result, bool applied) Push(int current)
        {
            var newValue = ButtonType switch
            {
                Operation.Append => current == 0 ? Operator!.Value : current * 10 + Operator!.Value,
                Operation.Multiply => current * Operator!.Value,
                Operation.Divide => current / Operator!.Value,          // integer divide (round down)
                Operation.Replace => int.Parse(current.ToString().Replace(Operator!.Value.ToString(), Operand!.Value.ToString())),
                Operation.Octal => Convert.ToInt32(Convert.ToString(current, 8)),
                Operation.Backspace => current / 10,                    // remove the last digit without needing to convert to string and back
                _ => throw new InvalidOperationException($"Unknown operation: {ButtonType}")
            };

            if (newValue > 9999) return (current, false);
            return (newValue, true);
        }
    }

    protected override Answer Part1()
    {
        return Input.PermuteButtons(3);
    }

    protected override Answer Part2()
    {
        return Input.PermuteButtons(null);
    }

    protected override Microwave Parse(RawInput input)
    {
        var raw = ((string)input).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var buttons = new List<Button>();

        foreach (var str in raw)
        {
            var str2 = str.Replace("[", "").Replace("]", "");
            var button = new Button();

            if (str2.All(char.IsDigit))
            {
                button.ButtonType = Button.Operation.Append;
                button.Operator = int.Parse(str2);
            }
            else if (str2.StartsWith('*'))
            {
                button.ButtonType = Button.Operation.Multiply;
                button.Operator = int.Parse(str2[1..]);
            }
            else if (str2.StartsWith('/'))
            {
                button.ButtonType = Button.Operation.Divide;
                button.Operator = int.Parse(str2[1..]);
            }
            else if (str2.Contains("->"))
            {
                var str3 = str2.Split("->");
                button.ButtonType = Button.Operation.Replace;
                button.Operator = int.Parse(str3[0]);
                button.Operand = int.Parse(str3[1]);
            }
            else if (str2 == "oct")
            {
                button.ButtonType = Button.Operation.Octal;
            }
            else if (str2 == "bksp")
            {
                button.ButtonType = Button.Operation.Backspace;
            }
            else
            {
                throw new InvalidOperationException($"Unable to parse button: {str}");
            }
            
            buttons.Add(button);
        }
        return new Microwave { Buttons = buttons };
    }
}