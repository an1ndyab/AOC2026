using System;
using System.Collections.Generic;
using System.IO;
/*
 * ============================================================
 * PROBLEM: COUNT GRID-ALIGNED AND ROTATED SQUARES
 * ============================================================
 *
 * DESCRIPTION:
 * This program reads an N x N grid from an input text file,
 * where each position contains either '#' or '.'.
 *
 * The objective is to count all possible squares formed by
 * four '#' positions acting as the four corners of a square.
 *
 * The program calculates three results:
 *
 * 1. GRID-ALIGNED SQUARES:
 *    Counts squares whose sides are parallel to the grid axes.
 *    All four corners must contain '#'.
 *
 * 2. ROTATED SQUARES:
 *    Counts squares whose sides are not parallel to the grid axes.
 *    These squares can have any valid rotation angle.
 *    All four corners must contain '#'.
 *
 * 3. TOTAL SQUARES:
 *    Sum of grid-aligned and rotated squares.
 *
 * RULES:
 * - Only '#' positions can be used as square corners.
 * - All four sides of a square must have equal length.
 * - All four interior angles must be 90 degrees.
 * - Squares of all possible sizes are considered.
 * - Characters between corners can be either '.' or '#'.
 * - Each unique square is counted exactly once.
 *
 * APPROACH:
 *
 * Grid-aligned squares:
 * - Iterate through every possible square size.
 * - Check all possible top-left corner positions.
 * - Verify that all four corners contain '#'.
 *
 * Rotated squares:
 * - Select every possible pair of '#' positions.
 * - Treat the selected points as a potential square side.
 * - Rotate the side vector by 90 degrees in both directions.
 * - Calculate the remaining two corners.
 * - Verify that both calculated corners contain '#'.
 * - Divide the detected count by 4 to remove duplicates.
 *
 * Finally:
 * Rotated Squares = All Squares - Grid-Aligned Squares
 * Total Squares   = Grid-Aligned Squares + Rotated Squares
 *
 * EXAMPLE:
 *
 * Input:
 * #####
 * #####
 * #####
 * #####
 * #####
 *
 * Output:
 * Grid-aligned squares: 30
 * Rotated squares: 20
 * Total squares: 50
 *
 * PERFORMANCE:
 * N = Grid dimension
 * M = Number of '#' positions
 *
 * Grid-aligned counting: O(N^3)
 * All-square counting:   O(M^2)
 * Overall complexity:    O(N^3 + M^2)
 *
 * ============================================================
 */
class Program
{
    static void Main()
    {
        string filePath = "input.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        string[] grid = File.ReadAllLines(filePath);
        int n = grid.Length;

        // Validate grid
        if (n == 0)
        {
            Console.WriteLine("Grid is empty.");
            return;
        }

        foreach (string row in grid)
        {
            if (row.Length != n)
            {
                Console.WriteLine("Invalid grid size.");
                return;
            }

            foreach (char c in row)
            {
                if (c != '#' && c != '.')
                {
                    Console.WriteLine("Invalid grid character.");
                    return;
                }
            }
        }

        // Extract all # positions
        List<(int X, int Y)> points = new();

        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                if (grid[y][x] == '#')
                {
                    points.Add((x, y));
                }
            }
        }

        // Count grid-aligned squares
        long alignedSquares = CountAlignedSquares(grid, n);

        // Count all squares including rotated
        long allSquares = CountAllSquares(grid, points, n);

        // Rotated squares only
        long rotatedSquares = allSquares - alignedSquares;

        Console.WriteLine($"Grid size: {n} x {n}");
        Console.WriteLine($"Number
