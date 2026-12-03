namespace AOC.AOC2026;

public class Day3 : Day<Day3.Map>
{
    protected override string? SampleRawInput { get => "#####\n#####\n#####\n#####\n#####"; }
    protected override string? SampleRawInputPart2 { get => "#.###\n.##.#\n##.##\n.#.#.\n.##.#"; }

    public class Map
    {
        public required string[][] Grid { get; set; }
    }

    protected override Answer Part1()
    {
        return CountSquares(false);
    }

    protected override Answer Part2()
    {
        return CountSquares(true);
    }

    private int CountSquares(bool allowRotation)
    {
        var squares = 0;
        for (var x=0; x<Input.Grid.Length; x++)
        {
            for (var y=0; y<Input.Grid[x].Length; y++)
            {
                if (Input.Grid[x][y] != "#") continue;

                for (var sizeX = 1; x + sizeX < Input.Grid.Length; sizeX++)
                {
                    for (var sizeY = 0; y + sizeY < Input.Grid[x].Length && (allowRotation || sizeY == 0); sizeY++)
                    {
                        if (y + sizeX + sizeY >= Input.Grid[x].Length || x - sizeY < 0) continue;       // 3rd or 4th corner out of bounds
                        if (Input.Grid[x + sizeX][y + sizeY] == "#" &&
                            Input.Grid[x + sizeX - sizeY][y + sizeY + sizeX] == "#" &&
                            Input.Grid[x - sizeY][y + sizeX] == "#")
                        {
                            squares++;
                        }
                    }
                }
            }
        }
        return squares;
    }

    protected override Map Parse(RawInput input)
    {
        return new Map
        {
            Grid = input.Lines().Select(line => line.Select(c => c.ToString()).ToArray()).ToArray()
        };
    }
}