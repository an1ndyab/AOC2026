using System;
using System.Linq;

class Program
{
    static void Main()
    {
        const string pattern = "roygbv";
        const string reverseOrder = "rvbgyo";
        const char startChar = 'r';

        Console.Write("Enter instruction string: ");
        string instructions = Console.ReadLine() ?? "";
//Input: yrogyrrgyorvgoyoogyygvgoyggggyovogogggryygyggyygvygoorgrovvvrgrgggyoryygovogoogggyygooyyrgoyogroryooogggorgrooygvgooooggvoyogvvrooygyggyygyovoyrryogvrgrrvvggrryyoyoyggoooggogyygvgygyggryggoyoyyrgvoyyyyggyvrvggygggrooogrrryrgoryyrrryyvogggogggvgoogroyyyyrgoryooyyyoogvrgroyryoyyoyrryyogooyvyoogrgygggyogyvyogoyrrgyvogyggorvvvgyorogyvrrgrgogyovryggyvvyvygroryvyrygogvgvvgggrygroogoogrgogyrvyvogrvyogrgyrgggyyroorygoorygyoygoorygrvrogrrggrrvryoggrvyovgrooyoogoryryrroryggogyygoovyyggrrggvyggrrrorgrrvgovrgrrgyryyoyvogyyrggvygoroogvgvyvgvvyogoyrrygyygyrogyogggoyvyooryorovyoggovrooovgyyooyryooyygyygoyvyrrogrggyoroorvgogogyrovvooorgyyrrgvggooryyrrrorogroogvoroyovroggogogygrygooggryogvrgggryyvyooooryrgyyrrorrgrogvrgyrogyoryyvogvovogvoooroorrygrvogyorogyooyroyggrogygvgryrororvgygyygyrgyvryrrgryyyyvgrvoyryvggyooyyvvyroyygvgggoryyrrgoyrvovyryggoroygvyrogoyogvvoygrgvvrggovggrgogggogooorggogygvvyrgvgvyrgrgyoggyvgvyooooggooroyooyyvgrovrgyyoyoovrygvogyorrgoggyyyvgyyyvvoyoyrovyyrvygrogooogyyyrrvygogrvgyoooyygvgoygoyrrggroyvgggggygoggro
        if (instructions.Any(c => !pattern.Contains(c)))
        {
            Console.WriteLine("Invalid instruction characters.");
            return;
        }

        string optimizedInstructions =
            OptimizeInstructions(instructions, reverseOrder);

        long originalDistance =
            CalculateTraversal(instructions, pattern, startChar);

        long optimizedDistance =
            CalculateTraversal(optimizedInstructions, pattern, startChar);

        Console.WriteLine("\n===== RESULTS =====");

        Console.WriteLine($"Original Instructions : {instructions}");
        Console.WriteLine($"Original Distance     : {originalDistance}");

        Console.WriteLine($"Optimal Instructions  : {optimizedInstructions}");
        Console.WriteLine($"Maximum Distance      : {optimizedDistance}");

        Console.WriteLine(
            $"Additional Distance   : {optimizedDistance - originalDistance}");
    }

    static string OptimizeInstructions(
        string instructions,
        string reverseOrder)
    {
        // Group identical characters together
        // following reverse cyclic order: r -> v -> b -> g -> y -> o

        return new string(
            instructions
                .OrderBy(c => reverseOrder.IndexOf(c))
                .ToArray()
        );
    }

    static long CalculateTraversal(
        string instructions,
        string pattern,
        char startChar)
    {
        long totalDistance = 0;

        int currentIndex = pattern.IndexOf(startChar);

        foreach (char instruction in instructions)
        {
            int nextIndex = pattern.IndexOf(instruction);

            int distance =
                (nextIndex - currentIndex + pattern.Length)
                % pattern.Length;

            // Same character requires a complete cycle
            if (distance == 0)
                distance = pattern.Length;

            totalDistance += distance;

            currentIndex = nextIndex;
        }

        return totalDistance;
    }
}
