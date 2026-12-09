using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    /*
     * GRID TRACE RECONSTRUCTION
     *
     * PART 1:
     * Resolve damaged traces using deterministic deduction.
     * Unresolved cells remain '.'.
     *
     * PART 2:
     * Resolve all remaining cells using constraint propagation
     * and backtracking.
     *
     * The completed grid must form ONE SINGLE CLOSED LOOP.
     *
     * Pipe connections:
     *
     * | = Up + Down
     * - = Left + Right
     * F = Down + Right
     * 7 = Down + Left
     * L = Up + Right
     * J = Up + Left
     *
     * . = Damaged trace
     * # = Obstruction
     *
     * Every pipe has exactly two connections.
     * Every connection must be reciprocal.
     *
     * All non-obstruction cells must belong to one loop.
     *
     * Print time:
     *
     * | = 2 microseconds
     * - = 3 microseconds
     * F = 5 microseconds
     * 7 = 7 microseconds
     * L = 11 microseconds
     * J = 13 microseconds
     *
     * PositionFactor = 1 + row + 1000 * column
     *
     * TileTime = BaseTime * PositionFactor
     *
     * Rows and columns are zero-based.
     */

    const int U = 0;
    const int D = 1;
    const int L = 2;
    const int R = 3;

    static readonly int[] DR = { -1, 1, 0, 0 };
    static readonly int[] DC = { 0, 0, -1, 1 };

    static readonly int[] Opposite = { D, U, R, L };

    static readonly char[] PipeChars =
    {
        '|', '-', 'F', '7', 'L', 'J'
    };

    static readonly int[] PipeMasks =
    {
        (1 << U) | (1 << D),
        (1 << L) | (1 << R),
        (1 << D) | (1 << R),
        (1 << D) | (1 << L),
        (1 << U) | (1 << R),
        (1 << U) | (1 << L)
    };

    static readonly Dictionary<char, long> BaseTime = new()
    {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 }
    };

    const int ALL_PIPES = 63;

    static int H;
    static int W;

    static int[] Neighbors = Array.Empty<int>();
    static bool[] Obstructions = Array.Empty<bool>();

    static long SearchNodes = 0;

    static void Main()
    {
        string filePath = "AOC9_Input.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length == 0 || lines[0].Length == 0)
        {
            Console.WriteLine("Input grid is empty.");
            return;
        }

        H = lines.Length;
        W = lines[0].Length;

        char[,] originalGrid = new char[H, W];

        for (int r = 0; r < H; r++)
        {
            if (lines[r].Length != W)
            {
                Console.WriteLine("Invalid grid width.");
                return;
            }

            for (int c = 0; c < W; c++)
            {
                char ch = lines[r][c];

                if (ch != '.' &&
                    ch != '#' &&
                    Array.IndexOf(PipeChars, ch) < 0)
                {
                    Console.WriteLine(
                        $"Invalid character '{ch}' at ({r},{c}).");
                    return;
                }

                originalGrid[r, c] = ch;
            }
        }

        BuildNeighbors(originalGrid);

        // ==========================================
        // PART 1: DETERMINISTIC RECONSTRUCTION
        // ==========================================

        char[,] part1Grid = (char[,])originalGrid.Clone();

        int part1Restored = 0;
        int iterations = 0;

        bool changed;

        do
        {
            changed = false;
            iterations++;

            for (int r = 0; r < H; r++)
            {
                for (int c = 0; c < W; c++)
                {
                    if (part1Grid[r, c] != '.')
                        continue;

                    bool?[] edges = new bool?[4];

                    int trueCount = 0;
                    int falseCount = 0;

                    for (int dir = 0; dir < 4; dir++)
                    {
                        edges[dir] = EvaluateEdge(
                            part1Grid, r, c, dir);

                        if (edges[dir] == true)
                            trueCount++;

                        if (edges[dir] == false)
                            falseCount++;
                    }

                    if (trueCount == 2 || falseCount == 2)
                    {
                        bool[] finalEdges = new bool[4];

                        for (int dir = 0; dir < 4; dir++)
                        {
                            if (trueCount == 2)
                            {
                                finalEdges[dir] =
                                    edges[dir] == true;
                            }
                            else
                            {
                                finalEdges[dir] =
                                    edges[dir] != false;
                            }
                        }

                        char pipe = GetMatchingPipe(finalEdges);

                        if (pipe != '\0')
                        {
                            part1Grid[r, c] = pipe;

                            part1Restored++;
                            changed = true;
                        }
                    }
                }
            }

        } while (changed);

        long part1Time = CalculatePrintTime(part1Grid);

        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("PART 1: DETERMINISTIC SOLUTION");
        Console.WriteLine("================================");

        PrintGrid(part1Grid);

        Console.WriteLine();
        Console.WriteLine($"Iterations: {iterations}");
        Console.WriteLine($"Restored Tiles: {part1Restored}");
        Console.WriteLine(
            $"Remaining Unknown: {CountUnknown(part1Grid)}");

        Console.WriteLine(
            $"PART 1 PRINT TIME: {part1Time} microseconds");

        // ==========================================
        // PART 2: SINGLE CLOSED LOOP
        // ==========================================

        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("PART 2: SINGLE CLOSED LOOP");
        Console.WriteLine("================================");

        int[] domains = new int[H * W];

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                int index = r * W + c;

                char ch = part1Grid[r, c];

                if (ch == '#')
                {
                    domains[index] = 0;
                }
                else if (ch == '.')
                {
                    domains[index] = ALL_PIPES;
                }
                else
                {
                    int pipeIndex =
                        Array.IndexOf(PipeChars, ch);

                    domains[index] = 1 << pipeIndex;
                }
            }
        }

        SearchNodes = 0;

        bool solved = Solve(domains);

        if (!solved)
        {
            Console.WriteLine();
            Console.WriteLine(
                "No valid single closed-loop reconstruction exists.");

            Console.WriteLine(
                "Part 1 result remains available.");

            return;
        }

        char[,] part2Grid = BuildGridFromDomains(domains);

        if (!ValidateGrid(part2Grid) ||
            !ValidateSingleLoop(part2Grid))
        {
            Console.WriteLine(
                "Single-loop validation failed.");
            return;
        }

        long part2Time = CalculatePrintTime(part2Grid);

        PrintGrid(part2Grid);

        Console.WriteLine();
        Console.WriteLine(
            $"Additional Restored Tiles: " +
            $"{CountUnknown(part1Grid)}");

        Console.WriteLine(
            $"Remaining Unknown: {CountUnknown(part2Grid)}");

        Console.WriteLine($"Search Nodes: {SearchNodes}");

        Console.WriteLine(
            $"PART 2 PRINT TIME: {part2Time} microseconds");

        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("FINAL COMPARISON");
        Console.WriteLine("================================");

        Console.WriteLine(
            $"Part 1 Print Time: {part1Time}");

        Console.WriteLine(
            $"Part 2 Print Time: {part2Time}");

        Console.WriteLine(
            $"Difference: {part2Time - part1Time}");

        Console.WriteLine();
        Console.WriteLine(
            "Single Closed Loop: VALID");
    }

    // ==========================================
    // BUILD NEIGHBOR LOOKUP
    // ==========================================

    static void BuildNeighbors(char[,] grid)
    {
        int total = H * W;

        Neighbors = new int[total * 4];
        Obstructions = new bool[total];

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                int index = r * W + c;

                Obstructions[index] = grid[r, c] == '#';

                for (int dir = 0; dir < 4; dir++)
                {
                    int nr = r + DR[dir];
                    int nc = c + DC[dir];

                    Neighbors[index * 4 + dir] =
                        nr >= 0 && nr < H &&
                        nc >= 0 && nc < W
                        ? nr * W + nc
                        : -1;
                }
            }
        }
    }

    // ==========================================
    // EVALUATE NEIGHBOR CONNECTION
    // ==========================================

    static bool? EvaluateEdge(
        char[,] grid,
        int r,
        int c,
        int direction)
    {
        int nr = r + DR[direction];
        int nc = c + DC[direction];

        if (nr < 0 || nr >= H ||
            nc < 0 || nc >= W)
        {
            return false;
        }

        char neighbor = grid[nr, nc];

        if (neighbor == '#')
            return false;

        if (neighbor == '.')
            return null;

        int pipeIndex =
            Array.IndexOf(PipeChars, neighbor);

        if (pipeIndex < 0)
            return false;

        return (PipeMasks[pipeIndex] &
                (1 << Opposite[direction])) != 0;
    }

    // ==========================================
    // FIND PIPE FROM TWO CONNECTIONS
    // ==========================================

    static char GetMatchingPipe(bool[] edges)
    {
        int mask = 0;
        int count = 0;

        for (int dir = 0; dir < 4; dir++)
        {
            if (edges[dir])
            {
                mask |= 1 << dir;
                count++;
            }
        }

        if (count != 2)
            return '\0';

        for (int p = 0; p < 6; p++)
        {
            if (PipeMasks[p] == mask)
                return PipeChars[p];
        }

        return '\0';
    }

    // ==========================================
    // BACKTRACKING SOLVER
    // ==========================================

    static bool Solve(int[] domains)
    {
        SearchNodes++;

        if (!Propagate(domains))
            return false;

        // Reject a branch if the remaining possible
        // connections cannot link all trace cells.
        if (!CanStillFormSingleLoop(domains))
            return false;

        int bestCell = -1;
        int bestCount = int.MaxValue;

        for (int i = 0; i < domains.Length; i++)
        {
            if (Obstructions[i])
                continue;

            int count = CountBits(domains[i]);

            if (count > 1 && count < bestCount)
            {
                bestCount = count;
                bestCell = i;
            }
        }

        // All cells have one possible pipe.
        if (bestCell == -1)
        {
            char[,] candidateGrid =
                BuildGridFromDomains(domains);

            // Crucial: validate inside the solver.
            // If this candidate has multiple loops,
            // return false so backtracking continues.
            return ValidateGrid(candidateGrid) &&
                   ValidateSingleLoop(candidateGrid);
        }

        int possibilities = domains[bestCell];

        for (int p = 0; p < 6; p++)
        {
            int bit = 1 << p;

            if ((possibilities & bit) == 0)
                continue;

            int[] trial = (int[])domains.Clone();

            trial[bestCell] = bit;

            if (Solve(trial))
            {
                Array.Copy(
                    trial, domains, domains.Length);

                return true;
            }
        }

        return false;
    }

    // ==========================================
    // CONSTRAINT PROPAGATION
    // ==========================================

    static bool Propagate(int[] domains)
    {
        bool changed;

        do
        {
            changed = false;

            for (int cell = 0; cell < domains.Length; cell++)
            {
                if (Obstructions[cell])
                    continue;

                int domain = domains[cell];
                int newDomain = 0;

                for (int p = 0; p < 6; p++)
                {
                    int bit = 1 << p;

                    if ((domain & bit) == 0)
                        continue;

                    if (IsCandidateValid(cell, p, domains))
                        newDomain |= bit;
                }

                if (newDomain == 0)
                    return false;

                if (newDomain != domain)
                {
                    domains[cell] = newDomain;
                    changed = true;
                }
            }

        } while (changed);

        return true;
    }

    // ==========================================
    // CHECK CANDIDATE PIPE COMPATIBILITY
    // ==========================================

    static bool IsCandidateValid(
        int cell,
        int pipeIndex,
        int[] domains)
    {
        int mask = PipeMasks[pipeIndex];

        for (int dir = 0; dir < 4; dir++)
        {
            bool connects =
                (mask & (1 << dir)) != 0;

            int neighbor =
                Neighbors[cell * 4 + dir];

            if (neighbor == -1)
            {
                if (connects)
                    return false;

                continue;
            }

            if (Obstructions[neighbor])
            {
                if (connects)
                    return false;

                continue;
            }

            bool compatible = false;

            for (int np = 0; np < 6; np++)
            {
                int bit = 1 << np;

                if ((domains[neighbor] & bit) == 0)
                    continue;

                bool neighborConnects =
                    (PipeMasks[np] &
                    (1 << Opposite[dir])) != 0;

                if (connects == neighborConnects)
                {
                    compatible = true;
                    break;
                }
            }

            if (!compatible)
                return false;
        }

        return true;
    }

    // ==========================================
    // CHECK WHETHER ONE LOOP IS STILL POSSIBLE
    // ==========================================

    static bool CanStillFormSingleLoop(int[] domains)
    {
        int start = -1;
        int totalTraces = 0;

        for (int i = 0; i < domains.Length; i++)
        {
            if (Obstructions[i])
                continue;

            totalTraces++;

            if (start == -1)
                start = i;
        }

        if (totalTraces < 4)
            return false;

        bool[] visited = new bool[domains.Length];

        Queue<int> queue = new();

        queue.Enqueue(start);
        visited[start] = true;

        int visitedCount = 0;

        while (queue.Count > 0)
        {
            int cell = queue.Dequeue();

            visitedCount++;

            for (int dir = 0; dir < 4; dir++)
            {
                int neighbor =
                    Neighbors[cell * 4 + dir];

                if (neighbor == -1 ||
                    Obstructions[neighbor] ||
                    visited[neighbor])
                {
                    continue;
                }

                // There must be at least one possible
                // pipe on each side that connects
                // through this edge.
                bool cellCanConnect = false;
                bool neighborCanConnect = false;

                for (int p = 0; p < 6; p++)
                {
                    if ((domains[cell] & (1 << p)) != 0 &&
                        (PipeMasks[p] & (1 << dir)) != 0)
                    {
                        cellCanConnect = true;
                    }

                    if ((domains[neighbor] & (1 << p)) != 0 &&
                        (PipeMasks[p] &
                         (1 << Opposite[dir])) != 0)
                    {
                        neighborCanConnect = true;
                    }
                }

                if (cellCanConnect && neighborCanConnect)
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return visitedCount == totalTraces;
    }

    // ==========================================
    // BUILD COMPLETED GRID FROM DOMAINS
    // ==========================================

    static char[,] BuildGridFromDomains(int[] domains)
    {
        char[,] grid = new char[H, W];

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                int index = r * W + c;

                if (Obstructions[index])
                {
                    grid[r, c] = '#';
                    continue;
                }

                int pipeIndex =
                    GetSinglePipe(domains[index]);

                grid[r, c] = pipeIndex >= 0
                    ? PipeChars[pipeIndex]
                    : '.';
            }
        }

        return grid;
    }

    // ==========================================
    // VALIDATE ALL PIPE CONNECTIONS
    // ==========================================

    static bool ValidateGrid(char[,] grid)
    {
        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                char ch = grid[r, c];

                if (ch == '#')
                    continue;

                int p = Array.IndexOf(PipeChars, ch);

                if (p < 0)
                    return false;

                int mask = PipeMasks[p];

                for (int dir = 0; dir < 4; dir++)
                {
                    bool connects =
                        (mask & (1 << dir)) != 0;

                    int nr = r + DR[dir];
                    int nc = c + DC[dir];

                    if (nr < 0 || nr >= H ||
                        nc < 0 || nc >= W)
                    {
                        if (connects)
                            return false;

                        continue;
                    }

                    char neighbor = grid[nr, nc];

                    if (neighbor == '#')
                    {
                        if (connects)
                            return false;

                        continue;
                    }

                    int np =
                        Array.IndexOf(PipeChars, neighbor);

                    if (np < 0)
                        return false;

                    bool neighborConnects =
                        (PipeMasks[np] &
                         (1 << Opposite[dir])) != 0;

                    if (connects != neighborConnects)
                        return false;
                }
            }
        }

        return true;
    }

    // ==========================================
    // VALIDATE EXACTLY ONE CLOSED LOOP
    // ==========================================

    static bool ValidateSingleLoop(char[,] grid)
    {
        bool[,] visited = new bool[H, W];

        int totalTraces = 0;
        int startR = -1;
        int startC = -1;

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                if (grid[r, c] == '#')
                    continue;

                totalTraces++;

                if (startR == -1)
                {
                    startR = r;
                    startC = c;
                }
            }
        }

        if (totalTraces < 4)
            return false;

        Queue<(int r, int c)> queue = new();

        queue.Enqueue((startR, startC));
        visited[startR, startC] = true;

        int visitedCount = 0;

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();

            visitedCount++;

            int pipeIndex =
                Array.IndexOf(PipeChars, grid[r, c]);

            if (pipeIndex < 0)
                return false;

            int mask = PipeMasks[pipeIndex];

            for (int dir = 0; dir < 4; dir++)
            {
                if ((mask & (1 << dir)) == 0)
                    continue;

                int nr = r + DR[dir];
                int nc = c + DC[dir];

                if (nr < 0 || nr >= H ||
                    nc < 0 || nc >= W)
                {
                    return false;
                }

                if (grid[nr, nc] == '#')
                    return false;

                int neighborIndex =
                    Array.IndexOf(PipeChars, grid[nr, nc]);

                if (neighborIndex < 0)
                    return false;

                // Connection must be reciprocal.
                if ((PipeMasks[neighborIndex] &
                    (1 << Opposite[dir])) == 0)
                {
                    return false;
                }

                if (!visited[nr, nc])
                {
                    visited[nr, nc] = true;
                    queue.Enqueue((nr, nc));
                }
            }
        }

        // Every non-obstruction cell must be visited.
        // Since every pipe has degree 2, a connected
        // component containing all traces is one cycle.
        return visitedCount == totalTraces;
    }

    // ==========================================
    // CALCULATE PRINT TIME
    // ==========================================

    static long CalculatePrintTime(char[,] grid)
    {
        long total = 0;

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                char tile = grid[r, c];

                if (!BaseTime.TryGetValue(
                    tile, out long baseTime))
                {
                    continue;
                }

                long positionFactor =
                    1L + r + 1000L * c;

                long tileTime = checked(
                    baseTime * positionFactor);

                total = checked(total + tileTime);
            }
        }

        return total;
    }

    // ==========================================
    // HELPER METHODS
    // ==========================================

    static int CountBits(int value)
    {
        int count = 0;

        while (value != 0)
        {
            value &= value - 1;
            count++;
        }

        return count;
    }

    static int GetSinglePipe(int domain)
    {
        if (CountBits(domain) != 1)
            return -1;

        for (int p = 0; p < 6; p++)
        {
            if ((domain & (1 << p)) != 0)
                return p;
        }

        return -1;
    }

    static int CountUnknown(char[,] grid)
    {
        int count = 0;

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                if (grid[r, c] == '.')
                    count++;
            }
        }

        return count;
    }

    static void PrintGrid(char[,] grid)
    {
        Console.WriteLine();

        for (int r = 0; r < H; r++)
        {
            for (int c = 0; c < W; c++)
            {
                Console.Write(grid[r, c]);
            }

            Console.WriteLine();
        }
    }
}
