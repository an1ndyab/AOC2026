using System;
using System.Collections.Generic;
using System.IO;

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
