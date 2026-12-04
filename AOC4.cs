using System;
using System.IO;
using System.Linq;

/*
 * ============================================================
 * BARCODE PRINTER - MINIMUM INSTRUCTIONS CALCULATOR
 * ============================================================
 *
 * PURPOSE:
 * This program calculates the minimum number of instructions
 * required to reproduce barcodes using a cyclic printer.
 *
 * PRINTER RULES:
 * 1. The printer repeats a given sequence of k characters
 *    until the required barcode length N is reached.
 * 2. Each character belongs to one of six colors:
 *    r, o, y, g, b, v.
 * 3. The wildcard '?' can represent any of these colors.
 * 4. A repeating sequence is valid when all known characters
 *    at positions having the same index modulo k match.
 * 5. The sequence length k does not need to divide N evenly.
 *
 * INPUT:
 * A text file (input.txt) containing barcodes, one per line.
 *
 * PROCESSING:
 * PART 1 - SEPARATE BARCODES:
 *   - Read each barcode independently.
 *   - Find its shortest valid repeating sequence.
 *   - Sum the minimum instruction counts for all barcodes.
 *
 * PART 2 - COMBINED BARCODE:
 *   - Remove all newlines and whitespace from the input.
 *   - Combine all barcodes into one continuous sequence.
 *   - Calculate the minimum instructions needed to reproduce
 *     the entire combined barcode.
 *
 * OUTPUT:
 *   - Total number of barcodes processed.
 *   - Total minimum instructions for separate barcodes.
 *   - Length of the combined barcode.
 *   - Minimum instructions for the combined barcode.
 *
 * ALGORITHM:
 * Test repeating sequence lengths k from 1 to N.
 * For each k, check whether known characters at positions
 * i % k are consistent, ignoring wildcard characters.
 * The first valid k is the minimum instruction count.
 *
 * TIME COMPLEXITY: O(N^2) worst case per barcode.
 * SPACE COMPLEXITY: O(N) for pattern validation.
 *
 * ============================================================
 */
class Program
{
    static void Main()
    {
        string filePath = "C:\\AOC4_Input.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        long totalInstructions = 0;
        int barcodeCount = 0;

        const string validColors = "roygbv?";

        // PART 1: Process each barcode separately
        foreach (string line in lines)
        {
            string barcode = new string(
                line.Where(c => !char.IsWhiteSpace(c)).ToArray()
            ).ToLowerInvariant();

            if (string.IsNullOrEmpty(barcode))
                continue;

            if (barcode.Any(c => !validColors.Contains(c)))
            {
                Console.WriteLine($"Invalid barcode: {barcode}");
                return;
            }

            int minInstructions = FindMinimumPattern(barcode);

            totalInstructions += minInstructions;
            barcodeCount++;
        }

        // PART 2: Combine all lines into one barcode
        string combinedBarcode = new string(
            File.ReadAllText(filePath)
                .Where(c => !char.IsWhiteSpace(c))
                .ToArray()
        ).ToLowerInvariant();

        int combinedInstructions =
            FindMinimumPattern(combinedBarcode);

        Console.WriteLine("===== RESULTS =====");

        Console.WriteLine(
            $"Total Barcodes: {barcodeCount}"
        );

        Console.WriteLine(
            $"Total Instructions (Separate): {totalInstructions}"
        );

        Console.WriteLine(
            $"Combined Barcode Length: {combinedBarcode.Length}"
        );

        Console.WriteLine(
            $"Total Instructions (Combined): {combinedInstructions}"
        );
    }

    static int FindMinimumPattern(string barcode)
    {
        int n = barcode.Length;

        for (int k = 1; k <= n; k++)
        {
            if (IsValidPattern(barcode, k))
                return k;
        }

        return n;
    }

    static bool IsValidPattern(string barcode, int k)
    {
        char[] pattern = new char[k];

        Array.Fill(pattern, '?');

        for (int i = 0; i < barcode.Length; i++)
        {
            char current = barcode[i];

            if (current == '?')
                continue;

            int position = i % k;

            if (pattern[position] == '?')
            {
                pattern[position] = current;
            }
            else if (pattern[position] != current)
            {
                return false;
            }
        }

        return true;
    }
}
