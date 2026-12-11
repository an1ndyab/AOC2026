using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Numerics;
using System.Text.RegularExpressions;

class Program
{
    /*
     * ============================================================
     * ACCUMULATOR INSTRUCTION PROCESSOR
     * ============================================================
     *
     * PART 1:
     * Execute all instructions sequentially starting with acc = 0.
     *
     * PART 2:
     * Given a target accumulator value, find every possible
     * integer starting value that produces the target.
     *
     * Supported instructions:
     *
     * acc = acc + y
     * acc = acc - y
     * acc = y - acc
     *
     * Optional conditions:
     *
     * if acc < z
     * if acc > z
     *
     * y and z can be positive or negative integers.
     *
     * PART 2 ALGORITHM:
     *
     * 1. Start with the target value.
     * 2. Process instructions in reverse order.
     * 3. Calculate the inverse arithmetic operation.
     * 4. Consider executed and skipped branches.
     * 5. Apply the original conditions.
     * 6. Merge overlapping or adjacent intervals.
     * 7. Continue until the first instruction.
     * 8. Count all possible starting values.
     *
     * BigInteger is used to prevent integer overflow.
     *
     * ============================================================
     */

    // ------------------------------------------------------------
    // Instruction representation
    // ------------------------------------------------------------

    class Instruction
    {
        public bool IsReverseSubtraction { get; set; }

        public char Operation { get; set; }

        public BigInteger Value { get; set; }

        public char? Condition { get; set; }

        public BigInteger Threshold { get; set; }

        public string OriginalText { get; set; } = "";
    }

    // ------------------------------------------------------------
    // Represents an inclusive interval [Start, End]
    // ------------------------------------------------------------

    class Interval
    {
        public BigInteger Start { get; set; }
        public BigInteger End { get; set; }

        public Interval(BigInteger start, BigInteger end)
        {
            Start = start;
            End = end;
        }

        public BigInteger Count => End - Start + 1;

        public override string ToString()
        {
            return Start == End
                ? Start.ToString()
                : $"[{Start}, {End}]";
        }
    }

    // ------------------------------------------------------------
    // Main
    // ------------------------------------------------------------

    static void Main()
    {
        string filePath = "AOC11_input.txt";

        // Part 1 initial accumulator
        BigInteger initialAcc = 2026;

        // Part 2 target accumulator
        BigInteger target = 2026;

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        List<Instruction> instructions;

        try
        {
            instructions = ReadInstructions(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Input error: {ex.Message}");
            return;
        }

        Console.WriteLine("====================================");
        Console.WriteLine("PART 1 - FORWARD EXECUTION");
        Console.WriteLine("====================================");

        BigInteger finalAcc = ExecuteForward(
            instructions,
            initialAcc
        );

        Console.WriteLine($"Initial acc : {initialAcc}");
        Console.WriteLine($"Final acc   : {finalAcc}");

        Console.WriteLine();

        Console.WriteLine("====================================");
        Console.WriteLine("PART 2 - REVERSE EXECUTION");
        Console.WriteLine("====================================");

        Console.WriteLine($"Target acc: {target}");

        List<Interval> possibleValues =
            ExecuteReverse(instructions, target);

        Console.WriteLine();
        Console.WriteLine("Possible starting acc intervals:");

        foreach (Interval interval in possibleValues)
        {
            Console.WriteLine(interval);
        }

        BigInteger totalCount = BigInteger.Zero;

        foreach (Interval interval in possibleValues)
        {
            totalCount += interval.Count;
        }

        Console.WriteLine();
        Console.WriteLine($"Total valid starting values: {totalCount}");

        // Verify a sample of starting values
        VerifyResults(instructions, possibleValues, target);
    }

    // ------------------------------------------------------------
    // Read and parse instructions
    // ------------------------------------------------------------

    static List<Instruction> ReadInstructions(string filePath)
    {
        List<Instruction> instructions = new();

        string pattern =
            @"^acc\s*=\s*(?:" +
            @"acc\s*(?<op>[+-])\s*(?<value>-?\d+)" +
            @"|" +
            @"(?<reverseValue>-?\d+)\s*-\s*acc" +
            @")" +
            @"(?:\s+if\s+acc\s*(?<condition>[<>])\s*" +
            @"(?<threshold>-?\d+))?$";

        int lineNumber = 0;

        foreach (string line in File.ReadLines(filePath))
        {
            lineNumber++;

            string text = line.Trim();

            if (string.IsNullOrWhiteSpace(text))
                continue;

            Match match = Regex.Match(
                text,
                pattern,
                RegexOptions.IgnoreCase
            );

            if (!match.Success)
            {
                throw new FormatException(
                    $"Invalid instruction at line {lineNumber}: {text}"
                );
            }

            Instruction instruction = new();

            instruction.OriginalText = text;

            if (match.Groups["reverseValue"].Success)
            {
                // Format: acc = y - acc

                instruction.IsReverseSubtraction = true;

                instruction.Value = BigInteger.Parse(
                    match.Groups["reverseValue"].Value
                );

                instruction.Operation = '-';
            }
            else
            {
                // Format: acc = acc + y
                // Format: acc = acc - y

                instruction.IsReverseSubtraction = false;

                instruction.Operation =
                    match.Groups["op"].Value[0];

                instruction.Value = BigInteger.Parse(
                    match.Groups["value"].Value
                );
            }

            if (match.Groups["condition"].Success)
            {
                instruction.Condition =
                    match.Groups["condition"].Value[0];

                instruction.Threshold = BigInteger.Parse(
                    match.Groups["threshold"].Value
                );
            }

            instructions.Add(instruction);
        }

        return instructions;
    }

    // ------------------------------------------------------------
    // PART 1: Forward execution
    // ------------------------------------------------------------

    static BigInteger ExecuteForward(
        List<Instruction> instructions,
        BigInteger initialAcc)
    {
        BigInteger acc = initialAcc;

        foreach (Instruction instruction in instructions)
        {
            if (!ConditionSatisfied(instruction, acc))
                continue;

            if (instruction.IsReverseSubtraction)
            {
                // acc = y - acc

                acc = instruction.Value - acc;
            }
            else if (instruction.Operation == '+')
            {
                // acc = acc + y

                acc += instruction.Value;
            }
            else
            {
                // acc = acc - y

                acc -= instruction.Value;
            }
        }

        return acc;
    }

    // ------------------------------------------------------------
    // Evaluate condition
    // ------------------------------------------------------------

    static bool ConditionSatisfied(
        Instruction instruction,
        BigInteger acc)
    {
        if (instruction.Condition == null)
            return true;

        if (instruction.Condition == '<')
            return acc < instruction.Threshold;

        if (instruction.Condition == '>')
            return acc > instruction.Threshold;

        throw new InvalidOperationException(
            "Unsupported condition."
        );
    }

    // ------------------------------------------------------------
    // PART 2: Reverse execution
    // ------------------------------------------------------------

    static List<Interval> ExecuteReverse(
        List<Instruction> instructions,
        BigInteger target)
    {
        // Initially only the exact target is possible.

        List<Interval> possibleValues = new()
        {
            new Interval(target, target)
        };

        // Process instructions backward.

        for (int i = instructions.Count - 1; i >= 0; i--)
        {
            Instruction instruction = instructions[i];

            List<Interval> previousValues = new();

            foreach (Interval interval in possibleValues)
            {
                // -----------------------------------------
                // Branch 1: Instruction was executed
                // -----------------------------------------

                Interval reversed =
                    ReverseArithmetic(instruction, interval);

                // Restrict to values satisfying the condition.

                Interval? executedInterval =
                    ApplyCondition(
                        reversed,
                        instruction,
                        true
                    );

                if (executedInterval != null)
                {
                    previousValues.Add(executedInterval);
                }

                // -----------------------------------------
                // Branch 2: Instruction was skipped
                // -----------------------------------------

                if (instruction.Condition != null)
                {
                    // If skipped, accumulator remains unchanged.

                    Interval? skippedInterval =
                        ApplyCondition(
                            interval,
                            instruction,
                            false
                        );

                    if (skippedInterval != null)
                    {
                        previousValues.Add(skippedInterval);
                    }
                }
            }

            // Merge overlapping and adjacent intervals.

            possibleValues = MergeIntervals(previousValues);

            if (possibleValues.Count == 0)
                break;
        }

        return possibleValues;
    }

    // ------------------------------------------------------------
    // Reverse arithmetic operation
    // ------------------------------------------------------------

    static Interval ReverseArithmetic(
        Instruction instruction,
        Interval interval)
    {
        BigInteger left = interval.Start;
        BigInteger right = interval.End;

        if (instruction.IsReverseSubtraction)
        {
            // Forward:
            // acc = y - acc
            //
            // Reverse:
            // previousAcc = y - currentAcc

            return new Interval(
                instruction.Value - right,
                instruction.Value - left
            );
        }

        if (instruction.Operation == '+')
        {
            // Forward:
            // acc = acc + y
            //
            // Reverse:
            // previousAcc = acc - y

            return new Interval(
                left - instruction.Value,
                right - instruction.Value
            );
        }

        // Forward:
        // acc = acc - y
        //
        // Reverse:
        // previousAcc = acc + y

        return new Interval(
            left + instruction.Value,
            right + instruction.Value
        );
    }

    // ------------------------------------------------------------
    // Apply condition to interval
    //
    // executed = true:
    //   Condition must be true.
    //
    // executed = false:
    //   Condition must be false.
    // ------------------------------------------------------------

    static Interval? ApplyCondition(
        Interval interval,
        Instruction instruction,
        bool executed)
    {
        if (instruction.Condition == null)
        {
            return executed ? interval : null;
        }

        BigInteger start = interval.Start;
        BigInteger end = interval.End;

        BigInteger z = instruction.Threshold;

        if (instruction.Condition == '<')
        {
            if (executed)
            {
                // acc < z

                end = BigInteger.Min(end, z - 1);
            }
            else
            {
                // acc >= z

                start = BigInteger.Max(start, z);
            }
        }
        else if (instruction.Condition == '>')
        {
            if (executed)
            {
                // acc > z

                start = BigInteger.Max(start, z + 1);
            }
            else
            {
                // acc <= z

                end = BigInteger.Min(end, z);
            }
        }

        if (start > end)
            return null;

        return new Interval(start, end);
    }

    // ------------------------------------------------------------
    // Merge overlapping or adjacent intervals
    // ------------------------------------------------------------

    static List<Interval> MergeIntervals(
        List<Interval> intervals)
    {
        if (intervals.Count == 0)
            return new List<Interval>();

        List<Interval> sorted = intervals
            .OrderBy(x => x.Start)
            .ThenBy(x => x.End)
            .ToList();

        List<Interval> merged = new();

        BigInteger currentStart = sorted[0].Start;
        BigInteger currentEnd = sorted[0].End;

        for (int i = 1; i < sorted.Count; i++)
        {
            Interval next = sorted[i];

            if (next.Start <= currentEnd + 1)
            {
                // Overlapping or adjacent intervals.

                currentEnd = BigInteger.Max(
                    currentEnd,
                    next.End
                );
            }
            else
            {
                merged.Add(
                    new Interval(currentStart, currentEnd)
                );

                currentStart = next.Start;
                currentEnd = next.End;
            }
        }

        merged.Add(
            new Interval(currentStart, currentEnd)
        );

        return merged;
    }

    // ------------------------------------------------------------
    // Verify reverse results using forward execution
    //
    // Tests endpoints and midpoint of each interval.
    // This is a sanity check, not exhaustive verification.
    // ------------------------------------------------------------

    static void VerifyResults(
        List<Instruction> instructions,
        List<Interval> intervals,
        BigInteger target)
    {
        Console.WriteLine();
        Console.WriteLine("Verification:");

        int verified = 0;
        int failed = 0;

        foreach (Interval interval in intervals)
        {
            HashSet<BigInteger> samples = new()
            {
                interval.Start,
                interval.End,
                (interval.Start + interval.End) / 2
            };

            foreach (BigInteger startAcc in samples)
            {
                BigInteger result =
                    ExecuteForward(instructions, startAcc);

                if (result == target)
                {
                    verified++;
                }
                else
                {
                    failed++;

                    Console.WriteLine(
                        $"FAILED: Start={startAcc}, Result={result}"
                    );
                }
            }
        }

        Console.WriteLine($"Verified samples: {verified}");
        Console.WriteLine($"Failed samples  : {failed}");
    }
}
