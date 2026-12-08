using System;
using System.Text;
/*
 * PROGRAM DESCRIPTION
 * -------------------
 * This program expands an input string using a special
 * reverse-and-append rule and extracts characters from
 * specific positions in the expanded string.
 *
 * INPUT:
 * 1. Original string containing characters.
 * 2. Starting position (x), using 1-based indexing.
 * 3. Number of characters to extract (y).
 *
 * STRING EXPANSION RULE:
 * The program expands the string through iterations.
 *
 * At iteration i:
 * 1. Extract i characters starting from position i.
 * 2. Reverse the extracted characters.
 * 3. Append the reversed characters to the end of the string.
 * 4. Use the expanded string for the next iteration.
 *
 * Example:
 * Original string: ABCDEFGHIJ
 *
 * Iteration 1: Extract A    -> Append A
 * Iteration 2: Extract BC   -> Append CB
 * Iteration 3: Extract CDE  -> Append EDC
 * Iteration 4: Extract DEFG -> Append GFED
 *
 * All string positions start from 1, not 0.
 *
 * PART 1 - NORMAL EXTRACTION:
 * ---------------------------
 * Expand the original string until it contains enough
 * characters to extract y characters starting at position x.
 *
 * Extract and display the requested substring.
 *
 * For large positions, virtual extraction is used instead
 * of constructing the entire expanded string.
 *
 * PART 2 - EXTRACTION AFTER 100 TRILLION CHARACTERS:
 * --------------------------------------------------
 * Consider the same string expanded to an extremely
 * large size.
 *
 * Extract y characters starting at position:
 *
 *     100000000000000 + x
 *
 * The program does not generate or store this enormous
 * expanded string.
 *
 * Instead, it calculates the required characters directly.
 *
 * OPTIMIZED EXTRACTION LOGIC:
 * ---------------------------
 * Each iteration i increases the string length by i.
 *
 * Therefore, after n iterations:
 *
 *     Length = OriginalLength + n * (n + 1) / 2
 *
 * Using this formula, the program determines which
 * iteration created a character at a given position.
 *
 * Since appended characters are reversed copies of
 * existing characters, their positions can be traced
 * backward to earlier positions in the string.
 *
 * This process continues until the position reaches
 * the original input string.
 *
 * The corresponding original character is then returned.
 *
 * OUTPUT:
 * PART 1:
 * - Number of iterations required for normal expansion.
 * - Expanded string length.
 * - Extracted substring starting at position x.
 *
 * PART 2:
 * - Starting position (100000000000000 + x).
 * - Ending position.
 * - Number of iterations required.
 * - Extracted substring of length y.
 *
 * ADVANTAGES:
 * - Supports extremely large string positions using long.
 * - Avoids storing trillions of characters in memory.
 * - Uses mathematical calculations and reverse mapping.
 * - Produces exact characters following the expansion rules.
 * - Uses the same three inputs for both calculations.
 *
 * NOTE:
 * String positions are always 1-based.
 * Part 2 uses 100 trillion as a position offset.
 * The string is expanded virtually beyond that position
 * whenever necessary to extract all y characters.
 * Input: hqrnpjkg
 * start: 1244
 * length: 16
 */
class Program
{
    const long Offset = 100_000_000_000_000L;

    static void Main()
    {
        Console.Write("Enter original string: ");
        string input = Console.ReadLine() ?? "";

        Console.Write("Enter starting position (x): ");
        long x = long.Parse(Console.ReadLine()!);

        Console.Write("Enter extraction length (y): ");
        int y = int.Parse(Console.ReadLine()!);

        if (input.Length == 0 || x < 1 || y < 0)
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        long part2Start;
        long part2End;

        try
        {
            part2Start = checked(Offset + x);
            part2End = checked(part2Start + y - 1L);
            _ = checked(x + y - 1L);
        }
        catch (OverflowException)
        {
            Console.WriteLine("Requested position is too large.");
            return;
        }

        // ==========================================
        // PART 1: NORMAL EXPANSION
        // ==========================================

        Console.WriteLine("\nPART 1: Normal Expansion");

        long requiredLength = x + y - 1L;

        const long MaxNormalLength = 1_000_000;

        if (requiredLength <= MaxNormalLength)
        {
            StringBuilder current = new StringBuilder(input);

            int iteration = 1;

            while (current.Length < requiredLength)
            {
                int startIndex = iteration - 1;

                if ((long)startIndex + iteration > current.Length)
                {
                    Console.WriteLine("Expansion not possible.");
                    return;
                }

                char[] extracted = new char[iteration];

                current.CopyTo(
                    startIndex,
                    extracted,
                    0,
                    iteration);

                Array.Reverse(extracted);
                current.Append(extracted);

                iteration++;
            }

            string result = current.ToString((int)x - 1, y);

            Console.WriteLine("Iterations: " + (iteration - 1));
            Console.WriteLine("Expanded length: " + current.Length);
            Console.WriteLine("Extracted string: " + result);
        }
        else
        {
            // Calculate directly without building a huge string.
            Console.WriteLine("Using virtual extraction.");

            string result = ExtractVirtual(input, x, y);

            Console.WriteLine("Extracted string: " + result);
        }

        // ==========================================
        // PART 2: EXTRACT FROM 100 TRILLION + X
        // ==========================================

        Console.WriteLine("\nPART 2: Virtual Expansion");

        Console.WriteLine("Starting position: " + part2Start);
        Console.WriteLine("Ending position: " + part2End);

        long iterations = FindIteration(part2End, input.Length);

        Console.WriteLine("Iterations required: " + iterations);

        string part2Result =
            ExtractVirtual(input, part2Start, y);

        Console.WriteLine("Extracted string: " + part2Result);
    }

    // ==========================================
    // EXTRACT CHARACTERS WITHOUT EXPANDING STRING
    // ==========================================

    static string ExtractVirtual(
        string original,
        long startPosition,
        int length)
    {
        StringBuilder result = new StringBuilder(length);

        for (int j = 0; j < length; j++)
        {
            long position = startPosition + j;

            result.Append(GetCharacter(original, position));
        }

        return result.ToString();
    }

    // ==========================================
    // FIND ITERATION CONTAINING A POSITION
    // ==========================================

    static long FindIteration(
        long position,
        long initialLength)
    {
        if (position <= initialLength)
            return 0;

        long low = 1;
        long high = 1;

        // Find an upper bound safely.
        while (ExpandedLengthAtLeast(
            high, initialLength, position) == false)
        {
            high *= 2;
        }

        while (low < high)
        {
            long mid = low + (high - low) / 2;

            if (ExpandedLengthAtLeast(
                mid, initialLength, position))
            {
                high = mid;
            }
            else
            {
                low = mid + 1;
            }
        }

        return low;
    }

    // ==========================================
    // CHECK EXPANDED LENGTH WITHOUT OVERFLOW
    // ==========================================

    static bool ExpandedLengthAtLeast(
        long iteration,
        long initialLength,
        long position)
    {
        decimal length =
            (decimal)initialLength +
            (decimal)iteration * (iteration + 1) / 2;

        return length >= position;
    }

    // ==========================================
    // GET CHARACTER USING REVERSE POSITION MAPPING
    // ==========================================

    static char GetCharacter(
        string original,
        long position)
    {
        long initialLength = original.Length;

        while (position > initialLength)
        {
            long iteration =
                FindIteration(position, initialLength);

            long previousLength =
                initialLength +
                (iteration - 1) * iteration / 2;

            long offset =
                position - previousLength;

            // Iteration i extracts positions i through 2i-1,
            // reverses them, and appends them.
            position = 2 * iteration - offset;
        }

        return original[(int)position - 1];
    }
}
