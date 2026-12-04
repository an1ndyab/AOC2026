using System;
using System.IO;
using System.Linq;
/*
 * PROGRAM: Most and Least Common Numbers
 *
 * DESCRIPTION:
 * This program reads a list of integers from an input text file
 * and identifies the three most frequently occurring numbers
 * and the three least frequently occurring numbers.
 *
 * FUNCTIONALITY:
 * 1. Reads integer values from an input file (numbers.txt).
 * 2. Ignores empty lines and invalid numeric values.
 * 3. Groups identical numbers and counts their occurrences.
 * 4. Identifies the 3 most common distinct numbers based on
 *    their occurrence frequency in descending order.
 * 5. Identifies the 3 least common distinct numbers based on
 *    their occurrence frequency in ascending order.
 * 6. If multiple numbers have the same frequency, the smaller
 *    number is selected first.
 * 7. Calculates the product of the 3 most common numbers.
 * 8. Calculates the product of the 3 least common numbers.
 * 9. Displays the selected numbers, their occurrence counts,
 *    and their respective multiplication results.
 *
 * INPUT:
 * A text file containing one integer per line.
 *
 * OUTPUT:
 * - Top 3 most common numbers and their frequencies.
 * - Multiplication result of the 3 most common numbers.
 * - Bottom 3 least common numbers and their frequencies.
 * - Multiplication result of the 3 least common numbers.
 *
 * NOTES:
 * - Each distinct number is considered only once.
 * - Frequency determines the ranking of numbers.
 * - If fewer than 3 distinct numbers exist, the program
 *   processes only the available distinct numbers.
 * - Multiplication uses the long data type to support
 *   larger results, although overflow is still possible.
 */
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
