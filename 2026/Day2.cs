namespace AOC.AOC2026;

public class Day2 : Day<Day2.Program>
{
    protected override string? SampleRawInput { get => "obbvb"; }
    protected override string? SampleRawInputPart2 { get => "roygbvroygbvroygbv"; }

    private static readonly string Field = "roygbv";

    public class Program
    {
        public required string Instructions { get; set; }
    }

    protected override Answer Part1()
    {
        var pos = 0;
        var dist = 0;
        foreach (var c in Input.Instructions)
        {
            var thisDist = DistTo(Field[pos], c);
            dist += thisDist;
            pos = (pos + thisDist) % Field.Length;
        }

        return dist;
    }

    protected override Answer Part2()
    {
        var cts = new Dictionary<char, int>();
        foreach (var c in Input.Instructions)
        {
            if (!cts.ContainsKey(c))
                cts[c] = 0;
            cts[c]++;
        }

        var pos = 0;
        var dist = 0;

        while (cts.Sum(p => p.Value) > 0)
        {
            // count all to current waypoint
            dist += 6 * cts[Field[pos]];
            cts[Field[pos]] = 0;

            // stop if nothing left
            if (cts.Sum(p => p.Value) == 0) break;
            
            // move to next (furthest) waypoint
            var possibleNext = Field.Where(c => cts.ContainsKey(c) && cts[c] > 0).ToList();
            var newPos = Field.IndexOf(possibleNext.MaxBy(c => DistTo(Field[pos], c)));
            dist += DistTo(Field[pos], Field[newPos]);
            pos = newPos;
            cts[Field[newPos]]--;    // use up one instruction for the new color
        }

        return dist;
    }

    private static int DistTo(char cur, char inst)
    {
        var curPos = Field.IndexOf(cur);
        var instPos = Field.IndexOf(inst);
        if (curPos == instPos)
            return Field.Length;
        else if (instPos < curPos)
            return instPos + Field.Length - curPos;
        else
            return instPos - curPos;
    }

    protected override Program Parse(RawInput input)
    {
        // filter input to only include characters present in the field (exclude random newlines or whatever in file)
        return new Program
        {
            Instructions = new string([.. ((string)input).Where(Field.Contains)])
        };
    }
}