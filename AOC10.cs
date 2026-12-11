using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

/*
 * ============================================================
 * MULTI-GRID PATHFINDING SOLVER
 * ============================================================
 *
 * INPUT:
 *   input.txt contains multiple grids separated by blank lines.
 *
 * GRID SYMBOLS:
 *   # = Wall
 *   . = Accessible cell
 *   @ = Starting position
 *   S = Destination
 *
 * REGIONS:
 *   Complete rows and columns of # divide each grid into
 *   rectangular regions.
 *
 *   Every region must contain exactly one @ and one S.
 *
 * ============================================================
 * PART 1 - INDEPENDENT SHORTEST PATHS
 * ============================================================
 *
 * 1. Find all regions in a grid.
 * 2. Find the shortest path from @ to S in every region.
 * 3. Add the shortest-path lengths within each grid.
 * 4. Multiply these grid sums across all grids.
 *
 * Example:
 *
 *   Grid 1: 4 + 6 + 8 = 18
 *   Grid 2: 5 + 7 = 12
 *   Grid 3: 3 + 9 = 12
 *
 *   Part 1 result = 18 * 12 * 12 = 2592
 *
 * ============================================================
 * PART 2 - SIMULTANEOUS MOVEMENT
 * ============================================================
 *
 * All agents receive the same instruction simultaneously.
 *
 * Instructions:
 *   U = Up
 *   D = Down
 *   L = Left
 *   R = Right
 *
 * RULES:
 *
 * 1. Every instruction applies to every agent.
 *
 * 2. If an agent encounters a wall or region boundary,
 *    it remains in its current position.
 *
 * 3. Reaching S does NOT permanently stop an agent.
 *
 * 4. An agent at S may move away from S and return later.
 *
 * 5. The goal is reached only when ALL agents occupy
 *    their respective S cells simultaneously.
 *
 * 6. Find the minimum number of shared instructions.
 *
 * 7. Multiply these minimum counts across all grids.
 *
 * ============================================================
 * PART 2 OPTIMIZATION
 * ============================================================
 *
 * Instead of ordinary combined-state BFS, use A* search.
 *
 * Optimizations:
 *
 * 1. Precompute movement transitions for every accessible cell.
 *
 * 2. Precompute each cell's shortest distance to S.
 *
 * 3. Represent combined agent positions using compact
 *    mixed-radix BigInteger state encoding.
 *
 * 4. Use an admissible A* heuristic:
 *
 *       h(state) = maximum individual distance to S
 *
 *    Every agent can move at most one cell per instruction,
 *    so the shared sequence must be at least this long.
 *
 * 5. Skip states where an agent cannot reach S.
 *
 * 6. Avoid exploring a state again with an equal or
 *    worse instruction count.
 *
 * 7. Reconstruct the optimal shared instruction sequence.
 *
 * IMPORTANT:
 *
 * A* is still an exact algorithm here.
 * It finds the minimum shared instruction count.
 *
 * However, the combined state space can grow exponentially
 * with the number of regions.
 *
 * ============================================================
 * FINAL OUTPUT
 * ============================================================
 *
 * For every grid:
 *
 *   Part 1 sum
 *   Part 1 running product
 *   Part 2 minimum shared instructions
 *   Part 2 instruction sequence
 *   Part 2 running product
 *
 * Finally:
 *
 *   Part 1 final multiplication
 *   Part 1 final result
 *
 *   Part 2 final multiplication
 *   Part 2 final result
 *
 * BigInteger prevents multiplication overflow.
 *
 * ============================================================
 */

class Program
{
    // Direction order: Up, Down, Left, Right
    static readonly int[] DR = { -1, 1, 0, 0 };
    static readonly int[] DC = { 0, 0, -1, 1 };
    static readonly char[] DIR = { 'U', 'D', 'L', 'R' };

    class Region
    {
        public int Top, Bottom, Left, Right;

        public (int r, int c) Start;
        public (int r, int c) End;

        // Accessible cells within this region
        public List<(int r, int c)> Cells = new();

        // Maps coordinates to compact cell IDs
        public Dictionary<(int r, int c), int> CellIds = new();

        // Next[cellId, direction] = resulting cell ID
        public int[,] Next = null!;

        // Shortest distance from each cell to S
        public int[] DistanceToGoal = Array.Empty<int>();

        public int StartId;
        public int EndId;
    }

    static void Main()
    {
        string filePath = "AOC10_input.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        List<string[]> grids = ReadGrids(filePath);

        if (grids.Count == 0)
        {
            Console.WriteLine("No grids found.");
            return;
        }

        BigInteger part1Product = BigInteger.One;
        BigInteger part2Product = BigInteger.One;

        List<BigInteger> part1Sums = new();
        List<BigInteger> part2Minimums = new();

        bool allValid = true;

        Console.WriteLine($"Total grids: {grids.Count}");

        for (int gridIndex = 0;
             gridIndex < grids.Count;
             gridIndex++)
        {
            string[] grid = grids[gridIndex];

            Console.WriteLine();
            Console.WriteLine("======================================");
            Console.WriteLine($"GRID {gridIndex + 1}");
            Console.WriteLine("======================================");

            if (grid.Any(row => row.Length != grid[0].Length))
            {
                Console.WriteLine("Invalid grid dimensions.");
                allValid = false;
                continue;
            }

            List<Region> regions;

            try
            {
                regions = FindRegions(grid);

                if (regions.Count == 0)
                    throw new InvalidDataException(
                        "No regions found.");

                foreach (Region region in regions)
                    PrepareRegion(grid, region);
            }
            catch (InvalidDataException ex)
            {
                Console.WriteLine(ex.Message);
                allValid = false;
                continue;
            }

            Console.WriteLine($"Regions: {regions.Count}");

            // =================================================
            // PART 1
            // =================================================

            Console.WriteLine();
            Console.WriteLine("PART 1 - INDEPENDENT PATHS");

            BigInteger gridPart1Sum = BigInteger.Zero;
            bool reachable = true;

            for (int i = 0; i < regions.Count; i++)
            {
                Region region = regions[i];

                int distance =
                    region.DistanceToGoal[region.StartId];

                Console.WriteLine(
                    $"Region {i + 1}: {distance} instructions");

                if (distance < 0)
                {
                    reachable = false;
                }
                else
                {
                    gridPart1Sum += distance;
                }
            }

            if (!reachable)
            {
                Console.WriteLine(
                    "At least one region is unreachable.");

                allValid = false;
                continue;
            }

            part1Sums.Add(gridPart1Sum);
            part1Product *= gridPart1Sum;

            Console.WriteLine();
            Console.WriteLine(
                $"Part 1 Grid Sum: {gridPart1Sum}");

            Console.WriteLine(
                $"Part 1 Running Product: {part1Product}");

            // =================================================
            // PART 2
            // =================================================

            Console.WriteLine();
            Console.WriteLine("PART 2 - SHARED INSTRUCTIONS");

            string? instructions =
                FindSharedInstructionsAStar(regions);

            if (instructions == null)
            {
                Console.WriteLine(
                    "No simultaneous solution exists.");

                allValid = false;
                continue;
            }

            BigInteger sharedMinimum = instructions.Length;

            part2Minimums.Add(sharedMinimum);
            part2Product *= sharedMinimum;

            Console.WriteLine(
                $"Minimum Shared Instructions: {sharedMinimum}");

            Console.WriteLine(
                $"Instruction Sequence: {instructions}");

            Console.WriteLine(
                $"Part 2 Running Product: {part2Product}");

            Console.WriteLine();
            Console.WriteLine("GRID SUMMARY");

            Console.WriteLine(
                $"Part 1 Sum: {gridPart1Sum}");

            Console.WriteLine(
                $"Part 2 Minimum: {sharedMinimum}");
        }

        // =====================================================
        // FINAL RESULTS
        // =====================================================

        Console.WriteLine();
        Console.WriteLine("======================================");
        Console.WriteLine("FINAL RESULTS");
        Console.WriteLine("======================================");

        Console.WriteLine();
        Console.WriteLine("PART 1 - MULTIPLICATION");

        Console.WriteLine(
            string.Join(" * ", part1Sums));

        Console.WriteLine(
            allValid
                ? $"PART 1 FINAL RESULT: {part1Product}"
                : "PART 1 FINAL RESULT: Undefined");

        Console.WriteLine();
        Console.WriteLine("PART 2 - MULTIPLICATION");

        Console.WriteLine(
            string.Join(" * ", part2Minimums));

        Console.WriteLine(
            allValid
                ? $"PART 2 FINAL RESULT: {part2Product}"
                : "PART 2 FINAL RESULT: Undefined");
    }

    // =========================================================
    // READ GRIDS
    // =========================================================

    static List<string[]> ReadGrids(string filePath)
    {
        List<string[]> grids = new();
        List<string> current = new();

        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (current.Count > 0)
                {
                    grids.Add(current.ToArray());
                    current.Clear();
                }
            }
            else
            {
                current.Add(line);
            }
        }

        if (current.Count > 0)
            grids.Add(current.ToArray());

        return grids;
    }

    // =========================================================
    // IDENTIFY REGIONS
    // =========================================================

    static List<Region> FindRegions(string[] grid)
    {
        int rows = grid.Length;
        int cols = grid[0].Length;

        List<int> boundaryRows = new();
        List<int> boundaryCols = new();

        // Find complete horizontal walls
        for (int r = 0; r < rows; r++)
        {
            if (grid[r].All(ch => ch == '#'))
                boundaryRows.Add(r);
        }

        // Find complete vertical walls
        for (int c = 0; c < cols; c++)
        {
            bool allHash = true;

            for (int r = 0; r < rows; r++)
            {
                if (grid[r][c] != '#')
                {
                    allHash = false;
                    break;
                }
            }

            if (allHash)
                boundaryCols.Add(c);
        }

        List<Region> regions = new();

        for (int i = 0; i < boundaryRows.Count - 1; i++)
        {
            int top = boundaryRows[i] + 1;
            int bottom = boundaryRows[i + 1] - 1;

            if (top > bottom)
                continue;

            for (int j = 0; j < boundaryCols.Count - 1; j++)
            {
                int left = boundaryCols[j] + 1;
                int right = boundaryCols[j + 1] - 1;

                if (left > right)
                    continue;

                Region region = new()
                {
                    Top = top,
                    Bottom = bottom,
                    Left = left,
                    Right = right,
                    Start = (-1, -1),
                    End = (-1, -1)
                };

                int startCount = 0;
                int endCount = 0;

                for (int r = top; r <= bottom; r++)
                {
                    for (int c = left; c <= right; c++)
                    {
                        char ch = grid[r][c];

                        if (ch == '@')
                        {
                            region.Start = (r, c);
                            startCount++;
                        }
                        else if (ch == 'S')
                        {
                            region.End = (r, c);
                            endCount++;
                        }
                    }
                }

                if (startCount != 1 || endCount != 1)
                {
                    throw new InvalidDataException(
                        $"Invalid region: rows {top + 1}-{bottom + 1}, " +
                        $"columns {left + 1}-{right + 1}. " +
                        $"Found {startCount} @ and {endCount} S.");
                }

                regions.Add(region);
            }
        }

        return regions;
    }

    // =========================================================
    // PRECOMPUTE REGION MOVEMENTS AND DISTANCES
    // =========================================================

    static void PrepareRegion(string[] grid, Region region)
    {
        // Assign a compact ID to each accessible cell
        for (int r = region.Top; r <= region.Bottom; r++)
        {
            for (int c = region.Left; c <= region.Right; c++)
            {
                if (grid[r][c] == '#')
                    continue;

                int id = region.Cells.Count;

                region.Cells.Add((r, c));
                region.CellIds[(r, c)] = id;
            }
        }

        int count = region.Cells.Count;

        region.StartId = region.CellIds[region.Start];
        region.EndId = region.CellIds[region.End];

        region.Next = new int[count, 4];

        // Precompute the result of every movement
        for (int id = 0; id < count; id++)
        {
            var pos = region.Cells[id];

            for (int d = 0; d < 4; d++)
            {
                int nr = pos.r + DR[d];
                int nc = pos.c + DC[d];

                if (region.CellIds.TryGetValue(
                    (nr, nc), out int nextId))
                {
                    region.Next[id, d] = nextId;
                }
                else
                {
                    // Blocked movement: remain in place
                    region.Next[id, d] = id;
                }
            }
        }

        // Calculate shortest distances to S
        region.DistanceToGoal =
            Enumerable.Repeat(-1, count).ToArray();

        Queue<int> queue = new();

        region.DistanceToGoal[region.EndId] = 0;
        queue.Enqueue(region.EndId);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            int distance =
                region.DistanceToGoal[current];

            for (int d = 0; d < 4; d++)
            {
                int next = region.Next[current, d];

                if (region.DistanceToGoal[next] != -1)
                    continue;

                region.DistanceToGoal[next] = distance + 1;

                queue.Enqueue(next);
            }
        }
    }

    // =========================================================
    // PART 2 - OPTIMIZED A* SEARCH
    // =========================================================

    static string? FindSharedInstructionsAStar(
        List<Region> regions)
    {
        int count = regions.Count;

        // Mixed-radix multipliers
        BigInteger[] multipliers = new BigInteger[count];

        BigInteger multiplier = BigInteger.One;

        for (int i = 0; i < count; i++)
        {
            multipliers[i] = multiplier;

            multiplier *= regions[i].Cells.Count;
        }

        // Initial combined state
        int[] startPositions =
            regions.Select(r => r.StartId).ToArray();

        BigInteger startKey =
            EncodeState(startPositions, multipliers);

        // Goal combined state
        int[] goalPositions =
            regions.Select(r => r.EndId).ToArray();

        BigInteger goalKey =
            EncodeState(goalPositions, multipliers);

        if (startKey == goalKey)
            return "";

        // A* priority queue
        //
        // Priority:
        //   f = g + h
        //
        // g = instructions already executed
        // h = estimated remaining instructions

        PriorityQueue<
            (BigInteger key, int g),
            (long f, int negativeG)> open = new();

        Dictionary<BigInteger, int> bestDistance = new();

        Dictionary<BigInteger, (BigInteger parent, char move)>
            parent = new();

        int startH = Heuristic(startPositions, regions);

        if (startH < 0)
            return null;

        open.Enqueue(
            (startKey, 0),
            (startH, 0));

        bestDistance[startKey] = 0;

        while (open.Count > 0)
        {
            var current = open.Dequeue();

            BigInteger stateKey = current.key;
            int g = current.g;

            // Ignore outdated queue entries
            if (!bestDistance.TryGetValue(
                    stateKey, out int bestG) ||
                bestG != g)
            {
                continue;
            }

            // Goal: every agent at S simultaneously
            if (stateKey == goalKey)
            {
                return ReconstructInstructions(
                    stateKey,
                    startKey,
                    parent);
            }

            int[] positions =
                DecodeState(stateKey, regions, multipliers);

            // Try all four shared instructions
            for (int d = 0; d < 4; d++)
            {
                int[] nextPositions = new int[count];

                bool changed = false;

                // Every agent receives the same instruction
                for (int i = 0; i < count; i++)
                {
                    int nextId =
                        regions[i].Next[positions[i], d];

                    nextPositions[i] = nextId;

                    if (nextId != positions[i])
                        changed = true;
                }

                // Ignore instructions that move no agents
                if (!changed)
                    continue;

                BigInteger nextKey =
                    EncodeState(nextPositions, multipliers);

                int nextG = g + 1;

                // Skip if already reached more efficiently
                if (bestDistance.TryGetValue(
                        nextKey, out int oldG) &&
                    oldG <= nextG)
                {
                    continue;
                }

                int h = Heuristic(nextPositions, regions);

                // An agent cannot reach its destination
                if (h < 0)
                    continue;

                bestDistance[nextKey] = nextG;

                parent[nextKey] =
                    (stateKey, DIR[d]);

                long f = (long)nextG + h;

                // Prefer deeper states when f values tie
                open.Enqueue(
                    (nextKey, nextG),
                    (f, -nextG));
            }
        }

        // No simultaneous solution exists
        return null;
    }

    // =========================================================
    // A* HEURISTIC
    // =========================================================

    static int Heuristic(
        int[] positions,
        List<Region> regions)
    {
        int maxDistance = 0;

        for (int i = 0; i < positions.Length; i++)
        {
            int distance =
                regions[i].DistanceToGoal[positions[i]];

            if (distance < 0)
                return -1;

            maxDistance = Math.Max(maxDistance, distance);
        }

        return maxDistance;
    }

    // =========================================================
    // ENCODE COMBINED STATE
    // =========================================================

    static BigInteger EncodeState(
        int[] positions,
        BigInteger[] multipliers)
    {
        BigInteger key = BigInteger.Zero;

        for (int i = 0; i < positions.Length; i++)
        {
            key += positions[i] * multipliers[i];
        }

        return key;
    }

    // =========================================================
    // DECODE COMBINED STATE
    // =========================================================

    static int[] DecodeState(
        BigInteger key,
        List<Region> regions,
        BigInteger[] multipliers)
    {
        int count = regions.Count;

        int[] positions = new int[count];

        for (int i = 0; i < count; i++)
        {
            BigInteger radix = regions[i].Cells.Count;

            positions[i] =
                (int)((key / multipliers[i]) % radix);
        }

        return positions;
    }

    // =========================================================
    // RECONSTRUCT SHARED INSTRUCTION SEQUENCE
    // =========================================================

    static string ReconstructInstructions(
        BigInteger endKey,
        BigInteger startKey,
        Dictionary<BigInteger, (BigInteger parent, char move)>
            parent)
    {
        List<char> instructions = new();

        BigInteger current = endKey;

        while (current != startKey)
        {
            var info = parent[current];

            instructions.Add(info.move);

            current = info.parent;
        }

        instructions.Reverse();

        return new string(instructions.ToArray());
    }
}
