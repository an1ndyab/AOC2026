using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
/*
 * ================================================================
 * PROGRAM: Square Grid Center Finder and Coordinate Calculator
 * ================================================================
 *
 * PURPOSE:
 * --------
 * This program reads a square grid from a text file and solves
 * two problems:
 *
 * PART 1:
 * Find the center point or points of the square grid.
 *
 * PART 2:
 * Calculate the actual X,Y coordinates of point 2026 using
 * three reference points whose physical coordinates are known.
 *
 *
 * INPUT:
 * ------
 * The input comes from a text file named input.txt.
 *
 * Each line contains a point number followed by the numbers
 * of all points directly connected to it.
 *
 * Example:
 *
 * 1-2,4
 * 2-1,3,5
 * 3-2,6
 * 4-1,5,7
 * 5-2,4,6,8
 * 6-3,5,9
 * 7-4,8
 * 8-5,7,9
 * 9-6,8
 *
 * Here, 1-2,4 means point 1 is connected to points 2 and 4.
 *
 * All connections are horizontal or vertical.
 * Diagonal connections are not allowed.
 *
 * Point numbers can appear in any order and do not need to
 * follow the actual positions in the grid.
 *
 *
 * ================================================================
 * PART 1: FIND THE CENTER OF THE GRID
 * ================================================================
 *
 * STEP 1: BUILD THE GRID
 *
 * Read every line from the input file and create a graph.
 *
 * Each point becomes a node, and each connection becomes
 * an edge between two nodes.
 *
 * Connections are treated as bidirectional.
 *
 *
 * STEP 2: DETERMINE GRID SIZE
 *
 * Count the total number of unique points.
 *
 * Since the grid is square:
 *
 * Grid Size = Square Root of Total Points
 *
 * Example:
 *
 * 25 points = 5 x 5 grid
 * 36 points = 6 x 6 grid
 *
 *
 * STEP 3: FIND THE FOUR CORNERS
 *
 * In a regular square grid:
 *
 * Corner points have 2 connections.
 * Edge points have 3 connections.
 * Interior points have 4 connections.
 *
 * The program identifies the four corners by finding
 * points that have exactly two connections.
 *
 *
 * STEP 4: CALCULATE DISTANCES
 *
 * The program uses Breadth-First Search (BFS) to calculate
 * the shortest distance from each corner to every point.
 *
 * Distance means the minimum number of connections
 * required to travel between two points.
 *
 *
 * STEP 5: FIND THE CENTER
 *
 * For every point, find its maximum distance from
 * the four corners.
 *
 * The point or points with the smallest maximum
 * distance are considered the center.
 *
 * For odd-sized grids, there is one center point.
 *
 * For even-sized grids, there are four center points.
 *
 * Example:
 *
 * 5 x 5 grid = 1 center point
 * 6 x 6 grid = 4 center points
 *
 *
 * ================================================================
 * PART 2: CALCULATE THE PHYSICAL COORDINATES OF POINT 2026
 * ================================================================
 *
 * STEP 1: RECONSTRUCT GRID POSITIONS
 *
 * The input contains only point connections.
 * It does not contain row or column coordinates.
 *
 * The program reconstructs these positions automatically.
 *
 * First, one corner is selected as position (0,0).
 *
 * Another adjacent corner is used to determine
 * the direction of the rows.
 *
 * BFS distances from these corners are then used
 * to calculate the row and column of every point.
 *
 * This works even when point numbers are randomly assigned.
 *
 *
 * STEP 2: FIND THE IMPORTANT POINTS
 *
 * The program identifies the relative grid positions of:
 *
 * Point 1
 * Point 2
 * Point 3
 * Point 2026
 *
 * Each point receives a relative position:
 *
 * (Row, Column)
 *
 *
 * STEP 3: USE FIXED REFERENCE COORDINATES
 *
 * Three points have known physical X,Y coordinates:
 *
 * Point 1 = (47,30)
 * Point 2 = (29,59)
 * Point 3 = (56,35)
 *
 * These coordinates are hardcoded into the program.
 *
 * No additional input file is required.
 *
 *
 * STEP 4: CALCULATE THE COORDINATE TRANSFORMATION
 *
 * The reconstructed grid uses relative row and column
 * positions, while the known reference points use
 * physical X,Y coordinates.
 *
 * The program calculates a mathematical transformation
 * that converts relative grid positions into physical
 * coordinates.
 *
 * This is called an Affine Transformation.
 *
 * The formulas are:
 *
 * X = a * Row + b * Column + tx
 *
 * Y = d * Row + e * Column + ty
 *
 * Here:
 *
 * a, b, d, e = Transformation coefficients
 * tx, ty     = Translation values
 *
 * These six values are calculated using the three
 * known reference points.
 *
 * The three reference points must not lie on
 * the same straight line in the reconstructed grid.
 *
 *
 * STEP 5: CALCULATE POINT 2026
 *
 * After calculating the transformation, the program
 * finds the relative row and column of point 2026.
 *
 * It then applies the transformation formulas:
 *
 * X2026 = a * Row2026 + b * Column2026 + tx
 *
 * Y2026 = d * Row2026 + e * Column2026 + ty
 *
 * This gives the final physical X,Y coordinates
 * of point 2026.
 *
 *
 * ================================================================
 * OUTPUT:
 * ================================================================
 *
 * PART 1:
 *
 * - Total number of points
 * - Grid dimensions
 * - Four corner points
 * - Center point or points
 * - Maximum distance from the corners
 *
 * PART 2:
 *
 * - Relative coordinates of points 1, 2, 3 and 2026
 * - Fixed physical coordinates of the three reference points
 * - Calculated affine transformation
 * - Final physical X,Y coordinates of point 2026
 *
 *
 * ================================================================
 * IMPORTANT ASSUMPTIONS:
 * ================================================================
 *
 * 1. The input represents a complete square grid.
 *
 * 2. Every point is connected only to its immediate
 *    horizontal and vertical neighbors.
 *
 * 3. Point IDs can be randomly assigned.
 *
 * 4. The grid has no missing points or extra connections.
 *
 * 5. Points 1, 2, 3 and 2026 must exist in the input.
 *
 * 6. Points 1, 2 and 3 must not be collinear in the
 *    reconstructed grid.
 *
 * 7. Physical coordinates are assumed to follow a
 *    single affine transformation of the grid.
 *
 *
 * ================================================================
 * ALGORITHM AND PERFORMANCE:
 * ================================================================
 *
 * Breadth-First Search (BFS) is used to calculate
 * shortest distances between connected points.
 *
 * Four BFS traversals are used for Part 1.
 *
 * Part 2 reuses the origin distances and performs
 * another BFS from an adjacent corner.
 *
 * V = Number of points
 * E = Number of connections
 *
 * Time Complexity: O(V + E)
 * Space Complexity: O(V + E)
 *
 * This makes the solution efficient for large grids.
 *
 *
 * ================================================================
 * HOW TO RUN:
 * ================================================================
 *
 * Save the grid connections in AOC6_Input.txt.
 *
 * Run the application using:
 *
 * dotnet run -- AOC6_Input.txt
 *
 * The program automatically calculates both results.
 *
 * ================================================================
 */
class Program
{
    // Fixed physical coordinates of anchor points
    static readonly Dictionary<int, (double X, double Y)> Anchors = new()
    {
        { 1, (47.0, 30.0) },
        { 2, (29.0, 59.0) },
        { 3, (56.0, 35.0) }
    };

    const int TargetPoint = 2026;

    static void Main(string[] args)
    {
        try
        {
            string filePath = args.Length > 0
                ? args[0]
                : "AOC6_Input.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine(
                    $"Input file not found: {filePath}");
                return;
            }

            // ==========================================
            // READ GRAPH
            // ==========================================

            var graph = ReadGraph(filePath);

            int totalPoints = graph.Count;

            if (totalPoints == 0)
                throw new Exception("Input graph is empty.");

            int gridSize = (int)Math.Sqrt(totalPoints);

            if (gridSize * gridSize != totalPoints)
                throw new Exception(
                    "Invalid square grid: Point count is not a perfect square.");

            Console.WriteLine("=================================");
            Console.WriteLine("       GRID ANALYSIS");
            Console.WriteLine("=================================");

            Console.WriteLine($"Total points: {totalPoints}");
            Console.WriteLine(
                $"Grid dimensions: {gridSize} x {gridSize}");

            // Special case: 1x1 grid
            if (gridSize == 1)
            {
                Console.WriteLine(
                    $"Center point: {graph.Keys.First()}");

                Console.WriteLine(
                    "Part 2 requires a larger grid.");
                return;
            }

            // ==========================================
            // IDENTIFY CORNERS
            // ==========================================

            List<int> corners = graph
                .Where(x => x.Value.Count == 2)
                .Select(x => x.Key)
                .OrderBy(x => x)
                .ToList();

            if (corners.Count != 4)
                throw new Exception(
                    "Invalid square grid: Expected exactly four corners.");

            Console.WriteLine(
                "Corner points: " +
                string.Join(", ", corners));

            // ==========================================
            // PART 1 - FIND GRID CENTER
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("       PART 1 - GRID CENTER");
            Console.WriteLine("=================================");

            // Calculate shortest distances from each corner.
            var cornerDistances = corners
                .Select(c => BFS(graph, c))
                .ToList();

            // Ensure all points are reachable.
            if (cornerDistances.Any(
                d => d.Count != totalPoints))
            {
                throw new Exception(
                    "Invalid grid: Graph is disconnected.");
            }

            int minimumMaxDistance = int.MaxValue;

            List<int> centerPoints = new();

            foreach (int point in graph.Keys)
            {
                int maxDistance = cornerDistances
                    .Max(d => d[point]);

                if (maxDistance < minimumMaxDistance)
                {
                    minimumMaxDistance = maxDistance;

                    centerPoints.Clear();
                    centerPoints.Add(point);
                }
                else if (maxDistance == minimumMaxDistance)
                {
                    centerPoints.Add(point);
                }
            }

            centerPoints.Sort();

            Console.WriteLine(
                "Center point(s): " +
                string.Join(", ", centerPoints));

            Console.WriteLine(
                $"Maximum distance from corners: {minimumMaxDistance}");

            // ==========================================
            // PART 2 - RECONSTRUCT GRID COORDINATES
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine(" PART 2 - PHYSICAL COORDINATES");
            Console.WriteLine("=================================");

            // Select one corner as origin (0,0).
            int origin = corners[0];

            var distanceFromOrigin =
                BFS(graph, origin);

            // Identify the two corners adjacent
            // to the origin.
            var adjacentCorners = corners
                .Where(c =>
                    c != origin &&
                    distanceFromOrigin[c] == gridSize - 1)
                .OrderBy(c => c)
                .ToList();

            if (adjacentCorners.Count != 2)
                throw new Exception(
                    "Unable to identify adjacent grid corners.");

            // Select one adjacent corner as (N-1,0).
            int rowCorner = adjacentCorners[0];

            var distanceFromRowCorner =
                BFS(graph, rowCorner);

            // Dictionary:
            // Point ID -> (Row, Column)
            Dictionary<int, (int R, int C)> coordinates =
                new();

            foreach (int point in graph.Keys)
            {
                int d0 = distanceFromOrigin[point];
                int d1 = distanceFromRowCorner[point];

                // Distance equations:
                //
                // d0 = r + c
                // d1 = (N - 1 - r) + c
                //
                // Solving:
                //
                // c = (d0 + d1 - (N - 1)) / 2
                // r = d0 - c

                int numerator =
                    d0 + d1 - (gridSize - 1);

                if (numerator % 2 != 0)
                {
                    throw new Exception(
                        $"Invalid coordinate calculation for point {point}.");
                }

                int c = numerator / 2;
                int r = d0 - c;

                if (r < 0 || r >= gridSize ||
                    c < 0 || c >= gridSize)
                {
                    throw new Exception(
                        $"Point {point} is outside grid boundaries.");
                }

                coordinates[point] = (r, c);
            }

            // ==========================================
            // VALIDATE RECONSTRUCTED GRID
            // ==========================================

            if (coordinates.Values.Distinct().Count()
                != totalPoints)
            {
                throw new Exception(
                    "Reconstructed grid coordinates are not unique.");
            }

            // Map coordinates back to point IDs.
            var positionToPoint = coordinates.ToDictionary(
                x => x.Value,
                x => x.Key);

            foreach (var entry in coordinates)
            {
                int point = entry.Key;
                int r = entry.Value.R;
                int c = entry.Value.C;

                HashSet<int> expectedNeighbors = new();

                void AddNeighbor(int nr, int nc)
                {
                    if (positionToPoint.TryGetValue(
                        (nr, nc), out int neighbor))
                    {
                        expectedNeighbors.Add(neighbor);
                    }
                }

                AddNeighbor(r - 1, c);
                AddNeighbor(r + 1, c);
                AddNeighbor(r, c - 1);
                AddNeighbor(r, c + 1);

                if (!graph[point].SetEquals(expectedNeighbors))
                {
                    throw new Exception(
                        $"Invalid grid connections at point {point}.");
                }
            }

            Console.WriteLine(
                $"Origin point: {origin} -> (0,0)");

            Console.WriteLine(
                $"Row corner: {rowCorner} -> ({gridSize - 1},0)");

            // ==========================================
            // FIND KEY POINT COORDINATES
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("Relative grid coordinates:");

            int[] keyPoints = { 1, 2, 3, TargetPoint };

            foreach (int point in keyPoints)
            {
                if (coordinates.TryGetValue(
                    point, out var pos))
                {
                    Console.WriteLine(
                        $"Point {point}: Row={pos.R}, Column={pos.C}");
                }
                else
                {
                    Console.WriteLine(
                        $"Point {point}: NOT FOUND");
                }
            }

            // Ensure required points exist.
            foreach (int point in keyPoints)
            {
                if (!coordinates.ContainsKey(point))
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        $"Cannot calculate Part 2: Point {point} is missing.");
                    return;
                }
            }

            // ==========================================
            // GET RELATIVE ANCHOR POSITIONS
            // ==========================================

            var p1 = coordinates[1];
            var p2 = coordinates[2];
            var p3 = coordinates[3];

            var target = coordinates[TargetPoint];

            // ==========================================
            // GET FIXED PHYSICAL ANCHORS
            // ==========================================

            var q1 = Anchors[1];
            var q2 = Anchors[2];
            var q3 = Anchors[3];

            Console.WriteLine();
            Console.WriteLine("Fixed physical anchors:");

            Console.WriteLine(
                $"Point 1: ({q1.X}, {q1.Y})");

            Console.WriteLine(
                $"Point 2: ({q2.X}, {q2.Y})");

            Console.WriteLine(
                $"Point 3: ({q3.X}, {q3.Y})");

            // ==========================================
            // CALCULATE AFFINE TRANSFORMATION
            // ==========================================

            // Transformation:
            //
            // x = a*r + b*c + tx
            // y = d*r + e*c + ty

            // Relative coordinate differences
            double dr21 = p2.R - p1.R;
            double dc21 = p2.C - p1.C;

            double dr31 = p3.R - p1.R;
            double dc31 = p3.C - p1.C;

            // Calculate determinant.
            double determinant =
                dr21 * dc31 -
                dr31 * dc21;

            if (Math.Abs(determinant) < 1e-12)
            {
                throw new Exception(
                    "Relative anchor points 1, 2 and 3 are collinear. " +
                    "Cannot calculate a unique affine transformation.");
            }

            // Physical coordinate differences
            double dx21 = q2.X - q1.X;
            double dx31 = q3.X - q1.X;

            double dy21 = q2.Y - q1.Y;
            double dy31 = q3.Y - q1.Y;

            // ==========================================
            // SOLVE X COEFFICIENTS
            // ==========================================

            double a =
                (dx21 * dc31 -
                 dx31 * dc21) / determinant;

            double b =
                (dr21 * dx31 -
                 dr31 * dx21) / determinant;

            double tx =
                q1.X -
                a * p1.R -
                b * p1.C;

            // ==========================================
            // SOLVE Y COEFFICIENTS
            // ==========================================

            double d =
                (dy21 * dc31 -
                 dy31 * dc21) / determinant;

            double e =
                (dr21 * dy31 -
                 dr31 * dy21) / determinant;

            double ty =
                q1.Y -
                d * p1.R -
                e * p1.C;

            // ==========================================
            // PRINT TRANSFORMATION
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("Affine transformation:");

            Console.WriteLine(
                $"X = {a:F6} * r + {b:F6} * c + {tx:F6}");

            Console.WriteLine(
                $"Y = {d:F6} * r + {e:F6} * c + {ty:F6}");

            // ==========================================
            // CALCULATE POINT 2026
            // ==========================================

            double targetX =
                a * target.R +
                b * target.C +
                tx;

            double targetY =
                d * target.R +
                e * target.C +
                ty;

            // ==========================================
            // FINAL OUTPUT
            // ==========================================

            Console.WriteLine();
            Console.WriteLine("=================================");
            Console.WriteLine("           FINAL RESULT");
            Console.WriteLine("=================================");

            Console.WriteLine(
                $"Grid size: {gridSize} x {gridSize}");

            Console.WriteLine(
                $"Center point(s): {string.Join(", ", centerPoints)}");

            Console.WriteLine();

            Console.WriteLine(
                $"Point {TargetPoint} relative position: " +
                $"({target.R}, {target.C})");

            Console.WriteLine(
                $"Point {TargetPoint} physical X: {targetX:F6}");

            Console.WriteLine(
                $"Point {TargetPoint} physical Y: {targetY:F6}");

            Console.WriteLine();

            Console.WriteLine(
                $"ANSWER: ({targetX:F6}, {targetY:F6})");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine("ERROR: " + ex.Message);
        }
    }

    // ==========================================
    // READ GRAPH FROM FILE
    // ==========================================

    static Dictionary<int, HashSet<int>> ReadGraph(
        string filePath)
    {
        Dictionary<int, HashSet<int>> graph = new();

        foreach (string line in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Input example:
            // 1-2,3,4
            //
            // Point 1 is connected to 2, 3 and 4.

            string[] parts = line.Trim().Split('-', 2);

            if (parts.Length != 2)
            {
                throw new FormatException(
                    $"Invalid input line: {line}");
            }

            int point = int.Parse(parts[0].Trim());

            if (!graph.ContainsKey(point))
                graph[point] = new HashSet<int>();

            string[] neighbors = parts[1].Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string neighborText in neighbors)
            {
                int neighbor = int.Parse(
                    neighborText.Trim());

                if (neighbor == point)
                {
                    throw new FormatException(
                        $"Self-connection detected at point {point}.");
                }

                if (!graph.ContainsKey(neighbor))
                    graph[neighbor] = new HashSet<int>();

                // Undirected graph
                graph[point].Add(neighbor);
                graph[neighbor].Add(point);
            }
        }

        return graph;
    }

    // ==========================================
    // BREADTH-FIRST SEARCH
    // ==========================================

    static Dictionary<int, int> BFS(
        Dictionary<int, HashSet<int>> graph,
        int start)
    {
        Dictionary<int, int> distances = new();

        Queue<int> queue = new();

        distances[start] = 0;
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (int neighbor in graph[current])
            {
                if (!distances.ContainsKey(neighbor))
                {
                    distances[neighbor] =
                        distances[current] + 1;

                    queue.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }
}
