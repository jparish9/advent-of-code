namespace AOC.AOC2026;

public class Day6 : Day<Day6.LightGrid>
{
    protected override string? SampleRawInput { get => "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3"; }

    private Dictionary<int, int> _centers { get; set; } = [];

    public class LightGrid
    {
        public Dictionary<int, List<int>> Connections { get; set; } = [];

    }

    protected override Answer Part1()
    {
        var copy = Input.Connections.ToDictionary(p => p.Key, p => p.Value.ToList());            // make copy for reducing (so we can use the full input for part 2)

        while (copy.Count(p => p.Value.Count == 4) > 1)
        {
            Reduce(copy);
        }

        var center = copy.First(p => p.Value.Count == 4).Key;
        _centers[InputHashCode] = center;             // cache for part 2

        return center;
    }

    protected override Answer Part2()
    {
        // create an empty grid
        var grid = new int[(int)Math.Sqrt(Input.Connections.Count)][];
        for (var i=0; i<grid.Length; i++)
        {
            grid[i] = new int[grid.Length];
        }

        var copy = Input.Connections.ToDictionary(p => p.Key, p => p.Value.ToList());
        var offset = 0;

        // start with a corner (doesn't matter which connection, but lower-left so that we can trace edges clockwise via GridCardinals),
        // then trace out edges all the way around.  inset the corner, then repeat until we are at the (known) center
        var corner = Input.Connections.First(p => p.Value.Count == 2).Key;
        var x=0;
        var y=grid.Length-1;
        grid[x][y] = corner;
        var visited = new HashSet<int> { corner };

        for (; offset < grid.Length/2; offset++)
        {
            // reset x,y to lower-left corner (+offset)
            x = offset;
            y = grid.Length-1 - offset;

            if (offset != 0)
            {
                // with an inset corner, there should be exactly one node we can place here - the unvisited one that has both left and down (already placed) as connections
                var neighbors = new List<int>() { grid[x-1][y], grid[x][y+1] };

                var nodes = copy.Where(p => !visited.Contains(p.Key) && neighbors.All(n => p.Value.Contains(n))).Select(p => p.Key).ToList();
                if (nodes.Count == 1)
                {
                    var node = nodes[0];
                    grid[x][y] = node;
                    visited.Add(node);

                    Reduce(copy);       // discard previous outer edge
                }
                else
                {
                    Console.WriteLine("Unexpected number of nodes found for inset corner at " + x + ", " + y + ": " + nodes.Count);
                    Console.WriteLine("  Nodes: " + string.Join(", ", nodes));
                }
            }

            foreach (var (dx, dy) in GridCardinals)
            {
                while (true)            // continue in this direction until edge of [inset] grid
                {
                    var nx = x + dx;
                    var ny = y + dy;

                    if (nx - offset < 0 || ny - offset < 0 || nx + offset >= grid.Length || ny + offset >= grid.Length) break;      // outside of [inset] grid
                    if (grid[nx][ny] != 0) break;       // end of this trace around all 4 edges

                    var considering = copy[grid[x][y]];

                    var placed = false;

                    foreach (var node in considering)
                    {
                        if (visited.Contains(node)) continue;
                        if (copy[node].Count == 4) continue;           // interior node; ignore for edge placement

                        var valid = true;
                        foreach (var (dx2, dy2) in GridCardinals)
                        {
                            var nx2 = nx + dx2;
                            var ny2 = ny + dy2;
                            if (nx2 < 0 || ny2 < 0 || nx2 >= grid.Length || ny2 >= grid.Length) continue;
                            var neighborId = grid[nx2][ny2];
                            if (neighborId == 0) continue;
                            if (!Input.Connections[node].Contains(neighborId))           // check neighbor connections in ORIGINAL GRID (need to verify against edges already placed)
                            {
                                valid = false;
                                break;
                            }
                        }

                        if (valid)
                        {
                            grid[nx][ny] = node;
                            placed = true;
                            x = nx;
                            y = ny;
                            visited.Add(node);
                            break;
                        }
                    }

                    if (!placed)
                    {
                        Console.WriteLine("FAILED to place a node at " + nx + ", " + ny);
                        break;
                    }
                }
            }
        }

        grid[offset][offset] = _centers[InputHashCode];         // place the known center

        var known = new Dictionary<int, (int x, int y)>();
        int find;
        if (IsSampleInput)
        {
            known.Add(1, (11, 20));
            known.Add(2, (10, 22));
            known.Add(3, (12, 20));

            find = 7;
        }
        else
        {
            known.Add(1, (47, 30));
            known.Add(2, (29, 59));
            known.Add(3, (56, 35));

            find = 2026;
        }

        // with the known coordinates above, locate the target node (check reflections and rotations of the grid until the known nodes match the expected positions)
        var knownOneToTwo = (x: known[2].x - known[1].x, y: known[2].y - known[1].y);
        var currentOneToTwo = (x: FindInGrid(grid, 2).x - FindInGrid(grid, 1).x, y: FindInGrid(grid, 2).y - FindInGrid(grid, 1).y);
        var knownOneToThree = (x: known[3].x - known[1].x, y: known[3].y - known[1].y);
        var currentOneToThree = (x: FindInGrid(grid, 3).x - FindInGrid(grid, 1).x, y: FindInGrid(grid, 3).y - FindInGrid(grid, 1).y);

        var currentOneToFind = (x: FindInGrid(grid, find).x - FindInGrid(grid, 1).x, y: FindInGrid(grid, find).y - FindInGrid(grid, 1).y);

        var rotationsAndReflections = new List<(int topL, int topR, int botL, int botR)>
        {
            (1, 0, 0, 1),      // none
            (0, -1, 1, 0),      // 90 degrees rotation
            (-1, 0, 0, -1),     // 180 degrees rotation
            (0, 1, -1, 0),      // 270 degrees rotation
            (1, 0, 0, -1),      // reflection over horizontal axis
            (-1, 0, 0, 1),      // reflection over vertical axis
            (0, -1, -1, 0),     // reflection over diagonal (top-left to bottom-right)
            (0, 1, 1, 0)       // reflection over diagonal (top-right to bottom-left)
        };

        var result = (x: -1, y: -1);

        // test all
        foreach (var (topL, topR, botL, botR) in rotationsAndReflections)
        {
            if (currentOneToTwo.x * topL + currentOneToTwo.y * topR == knownOneToTwo.x &&
                currentOneToTwo.x * botL + currentOneToTwo.y * botR == knownOneToTwo.y)
            {
                // verify one-to-three
                if (currentOneToThree.x * topL + currentOneToThree.y * topR == knownOneToThree.x &&
                    currentOneToThree.x * botL + currentOneToThree.y * botR == knownOneToThree.y)
                {
                    // transform the one-to-find vector using the found transformation
                    var transformedOneToFind = (
                        x: currentOneToFind.x * topL + currentOneToFind.y * topR,
                        y: currentOneToFind.x * botL + currentOneToFind.y * botR
                    );

                    // translate
                    result = (x: transformedOneToFind.x + known[1].x, y: transformedOneToFind.y + known[1].y);

                    break;
                }
            }
        }

        return result.x + "," + result.y;
    }

    private static (int x, int y) FindInGrid(int[][] grid, int target)
    {
        for (var x = 0; x < grid.Length; x++)
        {
            for (var y = 0; y < grid[x].Length; y++)
            {
                if (grid[x][y] == target)
                {
                    return (x, y);
                }
            }
        }
        return (-1, -1);
    }

    private static void Reduce(Dictionary<int, List<int>> connections)
    {
        // unlink all of the edges and sides (any nodes with 2 or 3 connections)
        var unlink = connections.Where(p => p.Value.Count < 4).Select(p => p.Key).ToList();

        foreach (var key in unlink)
        {
            foreach (var connectedKey in connections[key].ToList())
            {
                connections[connectedKey].Remove(key);
            }

            connections.Remove(key);
        }
    }

    protected override LightGrid Parse(RawInput input)
    {
        var raw = input.Lines();

        var connections = new Dictionary<int, List<int>>();

        // log connections bilaterally
        foreach (var line in raw)
        {
            var parts = line.Split('-');
            var key = int.Parse(parts[0]);
            var values = parts[1].Split(',').Select(int.Parse).ToList();

            if (!connections.ContainsKey(key))
            {
                connections[key] = [];
            }

            connections[key].AddRange(values);
            
            foreach (var value in values)
            {
                if (!connections.ContainsKey(value))
                {
                    connections[value] = [];
                }
                connections[value].Add(key);
            }
        }

        return new LightGrid { Connections = connections };
    }
}