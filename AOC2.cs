using System;
using System.Linq;

/*
 * Problem: Maximum Character Traversal in an Infinite Repeating Pattern
 *
 * Description:
 * The program takes an instruction string and calculates the total
 * traversal distance over an infinitely repeating target pattern "roygbv".
 * Traversal always starts at character 'r'.
 *
 * Each instruction specifies the next character to visit.
 * Movement is always forward, and skipped characters count toward
 * the total distance. Visiting the same character again requires
 * traversing one complete cycle (6 positions).
 *
 * The program calculates traversal distances for three cases:
 *
 * 1. Original Instructions:
 *    Execute the instruction string without rearranging characters.
 *
 * 2. Forward Optimization:
 *    Group identical characters together following the order:
 *    r -> o -> y -> g -> b -> v
 *
 * 3. Reverse Optimization:
 *    Group identical characters together following the order:
 *    r -> v -> b -> g -> y -> o
 *
 * The program compares both optimized sequences and selects the one
 * producing the greatest traversal distance.
 *
 * Example:
 * Input Instructions : obbvb
 * Target Pattern     : roygbv (repeating infinitely)
 * Starting Character : r
 *
 * Original Distance  : 16
 * Forward Sequence   : obbbv  (Distance: 17)
 * Reverse Sequence   : vbbbo  (Distance: 25)
 *
 * Best Sequence      : vbbbo
 * Maximum Distance   : 25
 * Additional Distance: 9
 *
 * Note:
 * The optimization compares two predefined grouping strategies.
 * It does not guarantee the global maximum across all permutations.
 *
 * Time Complexity   : O(n log n)
 * Space Complexity  : O(n)
 *
 * The infinite target string is never generated in memory.
* Sample input: yrogyrrgyorvgoyoogyygvgoyggggyovogogggryygyggyygvygoorgrovvvrgrgggyoryygovogoogggyygooyyrgoyogroryooogggorgrooygvgooooggvoyogvvrooygyggyygyovoyrryogvrgrrvvggrryyoyoyggoooggogyygvgygyggryggoyoyyrgvoyyyyggyvrvggygggrooogrrryrgoryyrrryyvogggogggvgoogroyyyyrgoryooyyyoogvrgroyryoyyoyrryyogooyvyoogrgygggyogyvyogoyrrgyvogyggorvvvgyorogyvrrgrgogyovryggyvvyvygroryvyrygogvgvvgggrygroogoogrgogyrvyvogrvyogrgyrgggyyroorygoorygyoygoorygrvrogrrggrrvryoggrvyovgrooyoogoryryrroryggogyygoovyyggrrggvyggrrrorgrrvgovrgrrgyryyoyvogyyrggvygoroogvgvyvgvvyogoyrrygyygyrogyogggoyvyooryorovyoggovrooovgyyooyryooyygyygoyvyrrogrggyoroorvgogogyrovvooorgyyrrgvggooryyrrrorogroogvoroyovroggogogygrygooggryogvrgggryyvyooooryrgyyrrorrgrogvrgyrogyoryyvogvovogvoooroorrygrvogyorogyooyroyggrogygvgryrororvgygyygyrgyvryrrgryyyyvgrvoyryvggyooyyvvyroyygvgggoryyrrgoyrvovyryggoroygvyrogoyogvvoygrgvvrggovggrgogggogooorggogygvvyrgvgvyrgrgyoggyvgvyooooggooroyooyyvgrovrgyyoyoovrygvogyorrgoggyyyvgyyyvvoyoyrovyyrvygrogooogyyyrrvygogrvgyoooyygvgoygoyrrggroyvgggggygoggro
 */
class Program
{
    const string Pattern = "roygbv";
    const string ReversePattern = "rvbgyo";
    const char StartChar = 'r';

    static void Main()
    {
        Console.Write("Enter instruction string: ");
        string instructions = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(instructions))
        {
            Console.WriteLine("Instruction string cannot be empty.");
            return;
        }

        if (instructions.Any(c => !Pattern.Contains(c)))
        {
            Console.WriteLine("Invalid instruction characters.");
            Console.WriteLine("Allowed characters: r, o, y, g, b, v");
            return;
        }

        // Case 1: Original instructions
        long originalDistance =
            CalculateTraversal(instructions);

        // Case 2: Forward cyclic order
        string forwardInstructions =
            OptimizeInstructions(instructions, Pattern);

        long forwardDistance =
            CalculateTraversal(forwardInstructions);

        // Case 3: Reverse cyclic order
        string reverseInstructions =
            OptimizeInstructions(instructions, ReversePattern);

        long reverseDistance =
            CalculateTraversal(reverseInstructions);

        // Case 4: Select the better optimized solution
        string bestInstructions;
        long bestDistance;

        if (forwardDistance >= reverseDistance)
        {
            bestInstructions = forwardInstructions;
            bestDistance = forwardDistance;
        }
        else
        {
            bestInstructions = reverseInstructions;
            bestDistance = reverseDistance;
        }

        Console.WriteLine("\n========== RESULTS ==========");

        Console.WriteLine("\nOriginal:");
        Console.WriteLine($"Instructions : {instructions}");
        Console.WriteLine($"Distance     : {originalDistance}");

        Console.WriteLine("\nForward Optimization:");
        Console.WriteLine($"Instructions : {forwardInstructions}");
        Console.WriteLine($"Distance     : {forwardDistance}");

        Console.WriteLine("\nReverse Optimization:");
        Console.WriteLine($"Instructions : {reverseInstructions}");
        Console.WriteLine($"Distance     : {reverseDistance}");

        Console.WriteLine("\n========== BEST RESULT ==========");
        Console.WriteLine($"Instructions        : {bestInstructions}");
        Console.WriteLine($"Maximum Distance    : {bestDistance}");
        Console.WriteLine($"Additional Distance : {bestDistance - originalDistance}");
    }

    // Rearrange instructions based on specified order
    static string OptimizeInstructions(
        string instructions,
        string order)
    {
        return new string(
            instructions
                .OrderBy(c => order.IndexOf(c))
                .ToArray()
        );
    }

    // Calculate traversal distance over infinite repeating pattern
    static long CalculateTraversal(string instructions)
    {
        long totalDistance = 0;

        int currentIndex = Pattern.IndexOf(StartChar);

        foreach (char instruction in instructions)
        {
            int nextIndex = Pattern.IndexOf(instruction);

            int distance =
                (nextIndex - currentIndex + Pattern.Length)
                % Pattern.Length;

            // Same character requires one complete cycle
            if (distance == 0)
                distance = Pattern.Length;

            totalDistance = checked(totalDistance + distance);

            currentIndex = nextIndex;
        }

        return totalDistance;
    }
}
