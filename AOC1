using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        string filePath = @"C:\numbers.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"File not found: {filePath}");
            return;
        }

        var numbers = File.ReadLines(filePath)
            .Select(line => line.Trim())
            .Where(line => int.TryParse(line, out _))
            .Select(int.Parse)
            .ToList();

        if (numbers.Count == 0)
        {
            Console.WriteLine("No valid numbers found.");
            return;
        }

        // Group numbers and calculate occurrence count
        var frequencies = numbers
            .GroupBy(number => number)
            .Select(group => new
            {
                Number = group.Key,
                Count = group.Count()
            })
            .ToList();

        // 3 most common numbers
        var top3 = frequencies
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Number)
            .Take(3)
            .ToList();

        // 3 least common numbers
        var bottom3 = frequencies
            .OrderBy(x => x.Count)
            .ThenBy(x => x.Number)
            .Take(3)
            .ToList();

        // Multiply the 3 most common numbers
        long top3Product = top3.Aggregate(
            1L,
            (product, item) => product * item.Number);

        // Multiply the 3 least common numbers
        long bottom3Product = bottom3.Aggregate(
            1L,
            (product, item) => product * item.Number);


        Console.WriteLine("3 MOST COMMON NUMBERS");
        Console.WriteLine("---------------------");

        foreach (var item in top3)
        {
            Console.WriteLine(
                $"{item.Number} - {item.Count} occurrences");
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Multiplication result: {top3Product}");


        Console.WriteLine();
        Console.WriteLine("3 LEAST COMMON NUMBERS");
        Console.WriteLine("----------------------");

        foreach (var item in bottom3)
        {
            Console.WriteLine(
                $"{item.Number} - {item.Count} occurrences");
        }

        Console.WriteLine();
        Console.WriteLine(
            $"Multiplication result: {bottom3Product}");
    }
}
