namespace AOC.AOC2026;

public class Day4 : Day<Day4.Shipment>
{
    protected override string? SampleRawInput { get => "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???"; }
    protected override string? SampleRawInputPart2 { get => "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r"; }

    public class Shipment
    {
        public List<char[]> Barcodes { get; set; } = [];
    }

    protected override Answer Part1()
    {
        return Result();
    }

    protected override Answer Part2()
    {
        return Result();
    }

    private int Result()
    {
        var total = 0;
        foreach (var barcode in Input.Barcodes)
        {
            if (barcode.All(c => c == '?'))                 // special case, all '?' is a 1-cycle
            {
                total += 1;
                continue;
            }

            var minCycle = 9999;
            for (var i=1; i<=barcode.Length; i++)            // i = considered cycle length
            {
                var anyInvalid = false;
                for (var j=0; j<barcode.Length; j++)         // j = considered character location
                {
                    if (barcode[j] == '?') continue;

                    var validCycle = true;
                    for (var k = j-i; k >= 0; k -= i)           // k = considered charcter location +/- cycle length(s)
                    {
                        if (barcode[k] != '?' && barcode[k] != barcode[j]) 
                        {
                            validCycle = false;
                            break;
                        }
                    }

                    if (!validCycle) break;

                    for (var k = i+j; k < barcode.Length; k += i)
                    {
                        if (barcode[k] != '?' && barcode[k] != barcode[j])
                        {
                            validCycle = false;
                            break;
                        }
                    }

                    if (!validCycle)
                    {
                        anyInvalid = true;
                        break;
                    }
                }

                if (!anyInvalid)
                {
                    minCycle = i;
                    break;
                }
            }

            total += minCycle;
        }
        return total;
    }

    protected override Shipment Parse(RawInput input)
    {
        return new Shipment
        {
            Barcodes = IsPart2 ? [((string)input).Replace("\n", "").ToCharArray()]      // for part 2, the input is one long barcode
                : [.. input.Lines().Select(line => line.ToCharArray())]
        };
    }
}