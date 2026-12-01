namespace AOC.AOC2026;

public class Day1 : Day<Day1.Inventory>
{
    protected override string? SampleRawInput { get => "57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76"; }

    public class Inventory
    {
        public required List<int> Items { get; set; }

        public Dictionary<int, int> Counts { get; set; } = [];
    }

    protected override Answer Part1()
    {
        return Input.Counts.OrderByDescending(kv => kv.Value).Take(3).Aggregate(1, (p, kv) => p * kv.Key);
    }

    protected override Answer Part2()
    {
        return Input.Counts.OrderBy(kv => kv.Value).Take(3).Aggregate(1, (p, kv) => p * kv.Key);
    }

    protected override Inventory Parse(RawInput input)
    {
        var items = input.Lines().Select(int.Parse).ToList();
        var counts = new Dictionary<int, int>();
        foreach (var item in items)
        {
            if (!counts.ContainsKey(item)) counts[item] = 0;
            counts[item]++;
        }

        return new Inventory
        {
            Items = items,
            Counts = counts
        };
    }
}