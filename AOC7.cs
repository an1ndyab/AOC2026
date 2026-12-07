using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Globalization;

/*
 * PROGRAM: SHOVEL and X Location Solver
 *
 * PURPOSE:
 * Find the coordinates of SHOVEL first, then calculate X
 * using algebraic relationships between location instructions.
 *
 * INPUT:
 * Reads location instructions from input.txt.
 *
 * SUPPORTED INSTRUCTIONS:
 *
 * 1. Fixed location:
 *    A is at 100,200
 *
 * 2. Relative location:
 *    B is +10,+20 from A
 *
 * 3. Midpoint:
 *    C is between A and B
 *
 * PART 1 - SHOVEL:
 *
 * 1. Read and parse all instructions.
 * 2. Find locations that SHOVEL could depend on.
 * 3. Preserve duplicate instructions as alternatives.
 * 4. Try different combinations of definitions.
 * 5. Resolve SHOVEL recursively using memoization.
 * 6. Reject circular or missing dependencies.
 * 7. Score each solution using relevant instructions.
 * 8. Choose the best-supported solution.
 * 9. Store the calculated coordinates.
 *
 * PART 2 - X:
 *
 * 10. Convert location instructions into linear equations.
 *
 *     Example:
 *     JQ is between X and TKVK
 *
 *     Becomes:
 *     2*JQ - X - TKVK = 0
 *
 * 11. Include coordinates established by SHOVEL.
 *
 * 12. Use symbolic elimination to remove unknown locations.
 *
 * 13. Automatically detect algebraic equivalences.
 *
 *     Example:
 *     JQ is between X and TKVK
 *     JQ is between GBJ and TKVK
 *
 *     These imply:
 *     X = GBJ
 *
 * 14. Support vector cancellation across multiple equations.
 *
 * 15. Determine whether X has unique coordinates.
 *
 * 16. Print X or explain why it cannot be uniquely solved.
 *
 * IMPORTANT:
 *
 * - X does not need a direct location instruction.
 * - Intermediate locations do not need known coordinates.
 * - No location names are hardcoded except SHOVEL and X.
 * - All calculations use exact rational arithmetic.
 * - Contradictory equations are detected.
 * - SHOVEL is solved before X.
 *
 * PERFORMANCE:
 *
 * SHOVEL:
 * Exhaustive combinations of duplicate definitions.
 * Potentially exponential with many duplicates.
 *
 * X:
 * Sparse Gaussian elimination.
 * Can become expensive for very large equation systems.
 */

class Program
{
    // =====================================================
    // EXACT RATIONAL NUMBER
    // =====================================================

    readonly record struct Fraction
    {
        public BigInteger N { get; }
        public BigInteger D { get; }

        public Fraction(BigInteger n, BigInteger d)
        {
            if (d == 0)
                throw new DivideByZeroException();

            if (d < 0)
            {
                n = -n;
                d = -d;
            }

            BigInteger gcd = BigInteger.GreatestCommonDivisor(
                BigInteger.Abs(n), d);

            N = n / gcd;
            D = d / gcd;
        }

        public Fraction(long n) : this(n, 1) { }

        public static implicit operator Fraction(long n)
            => new(n);

        public static Fraction operator +(Fraction a, Fraction b)
            => new(a.N * b.D + b.N * a.D, a.D * b.D);

        public static Fraction operator -(Fraction a, Fraction b)
            => new(a.N * b.D - b.N * a.D, a.D * b.D);

        public static Fraction operator *(Fraction a, Fraction b)
            => new(a.N * b.N, a.D * b.D);

        public static Fraction operator /(Fraction a, Fraction b)
            => new(a.N * b.D, a.D * b.N);

        public static Fraction operator -(Fraction a)
            => new(-a.N, a.D);

        public bool IsZero => N == 0;

        public override string ToString()
        {
            if (D == 1)
                return N.ToString(CultureInfo.InvariantCulture);

            // Exact terminating decimal where possible.
            BigInteger d = D;
            int twos = 0;
            int fives = 0;

            while (d % 2 == 0)
            {
                d /= 2;
                twos++;
            }

            while (d % 5 == 0)
            {
                d /= 5;
                fives++;
            }

            if (d == 1)
            {
                int scale = Math.Max(twos, fives);

                BigInteger scaled = N
                    * BigInteger.Pow(2, scale - twos)
                    * BigInteger.Pow(5, scale - fives);

                string sign = scaled < 0 ? "-" : "";
                string digits = BigInteger.Abs(scaled).ToString();

                if (scale == 0)
                    return sign + digits;

                digits = digits.PadLeft(scale + 1, '0');

                return sign
                    + digits.Insert(digits.Length - scale, ".")
                        .TrimEnd('0')
                        .TrimEnd('.');
            }

            return $"{N}/{D}";
        }
    }

    readonly record struct Point(Fraction X, Fraction Y)
    {
        public static Point operator +(Point a, Point b)
            => new(a.X + b.X, a.Y + b.Y);

        public static Point operator -(Point a, Point b)
            => new(a.X - b.X, a.Y - b.Y);

        public static Point operator *(Point a, Fraction k)
            => new(a.X * k, a.Y * k);

        public static Point operator /(Point a, Fraction k)
            => new(a.X / k, a.Y / k);

        public override string ToString()
            => $"{X},{Y}";
    }

    // =====================================================
    // LOCATION RULES
    // =====================================================

    enum RuleType
    {
        Constant,
        Offset,
        Midpoint
    }

    class Rule
    {
        public string Name = "";
        public RuleType Type;

        public string Source1 = "";
        public string Source2 = "";

        public Point Value;

        public string Original = "";
    }

    static readonly Dictionary<string, List<Rule>> rules = new();

    static readonly HashSet<string> relevant = new();

    static readonly Dictionary<string, Rule> selected = new();

    static Dictionary<string, Point>? bestCoordinates;

    static Dictionary<string, Rule>? bestSelection;

    static int bestScore = -1;

    static readonly HashSet<Point> bestShovelPoints = new();

    static long combinationsChecked = 0;

    // =====================================================
    // MAIN
    // =====================================================

    static void Main()
    {
        try
        {
            string filePath = "Aoc7_input.txt";

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Input file not found.");
                return;
            }

            foreach (string line in File.ReadLines(filePath))
            {
                if (!string.IsNullOrWhiteSpace(line))
                    ParseRule(line.Trim());
            }

            Console.WriteLine("TOTAL LOCATIONS: " + rules.Count);
            Console.WriteLine(
                "TOTAL INSTRUCTIONS: " +
                rules.Values.Sum(x => x.Count));

            Console.WriteLine();

            // First solve SHOVEL.
            SolveShovel();

            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine();

            // Then solve X using algebraic elimination.
            SolveX();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // =====================================================
    // INPUT PARSING
    // =====================================================

    static Fraction ParseNumber(string text)
    {
        return new Fraction(
            BigInteger.Parse(
                text,
                CultureInfo.InvariantCulture),
            1);
    }

    static void AddRule(Rule rule)
    {
        if (!rules.ContainsKey(rule.Name))
            rules[rule.Name] = new List<Rule>();

        rules[rule.Name].Add(rule);
    }

    static void ParseRule(string line)
    {
        Match m;

        // A is at 100,200
        m = Regex.Match(
            line,
            @"^([A-Z]+)\s+is\s+at\s+([+-]?\d+),\s*([+-]?\d+)$");

        if (m.Success)
        {
            AddRule(new Rule
            {
                Name = m.Groups[1].Value,
                Type = RuleType.Constant,
                Value = new Point(
                    ParseNumber(m.Groups[2].Value),
                    ParseNumber(m.Groups[3].Value)),
                Original = line
            });

            return;
        }

        // B is +10,+20 from A
        m = Regex.Match(
            line,
            @"^([A-Z]+)\s+is\s+([+-]?\d+),\s*([+-]?\d+)\s+from\s+([A-Z]+)$");

        if (m.Success)
        {
            AddRule(new Rule
            {
                Name = m.Groups[1].Value,
                Type = RuleType.Offset,
                Value = new Point(
                    ParseNumber(m.Groups[2].Value),
                    ParseNumber(m.Groups[3].Value)),
                Source1 = m.Groups[4].Value,
                Original = line
            });

            return;
        }

        // C is between A and B
        m = Regex.Match(
            line,
            @"^([A-Z]+)\s+is\s+between\s+([A-Z]+)\s+and\s+([A-Z]+)$");

        if (m.Success)
        {
            AddRule(new Rule
            {
                Name = m.Groups[1].Value,
                Type = RuleType.Midpoint,
                Source1 = m.Groups[2].Value,
                Source2 = m.Groups[3].Value,
                Original = line
            });

            return;
        }

        throw new Exception("Invalid instruction: " + line);
    }

    // =====================================================
    // PART 1: SHOVEL DEPENDENCY RESOLUTION
    // =====================================================

    static void FindRelevant(string name)
    {
        if (!relevant.Add(name))
            return;

        if (!rules.TryGetValue(name, out var alternatives))
            return;

        foreach (Rule rule in alternatives)
        {
            if (rule.Type == RuleType.Offset)
            {
                FindRelevant(rule.Source1);
            }
            else if (rule.Type == RuleType.Midpoint)
            {
                FindRelevant(rule.Source1);
                FindRelevant(rule.Source2);
            }
        }
    }

    static void SolveShovel()
    {
        Console.WriteLine("SOLVING SHOVEL");
        Console.WriteLine("--------------");

        if (!rules.ContainsKey("SHOVEL"))
        {
            Console.WriteLine("SHOVEL is not defined.");
            return;
        }

        FindRelevant("SHOVEL");

        var locations = relevant
            .Where(rules.ContainsKey)
            .OrderBy(n => rules[n].Count)
            .ThenBy(n => n)
            .ToList();

        Console.WriteLine(
            $"Relevant locations: {locations.Count}");

        Console.WriteLine(
            $"Relevant instructions: " +
            locations.Sum(n => rules[n].Count));

        Search(locations, 0);

        if (bestCoordinates == null)
        {
            Console.WriteLine(
                "No valid SHOVEL solution found.");
            return;
        }

        Console.WriteLine(
            $"Combinations checked: {combinationsChecked}");

        Console.WriteLine(
            $"Instructions satisfied: {bestScore}");

        Console.WriteLine();

        if (bestShovelPoints.Count > 1)
        {
            Console.WriteLine(
                "Multiple equally supported SHOVEL coordinates:");

            foreach (Point p in bestShovelPoints
                .OrderBy(p => p.X.ToString())
                .ThenBy(p => p.Y.ToString()))
            {
                Console.WriteLine(p);
            }
        }
        else
        {
            Console.WriteLine("SHOVEL coordinates:");
            Console.WriteLine(bestCoordinates["SHOVEL"]);
        }

        Console.WriteLine();

        Console.WriteLine("Selected duplicate instructions:");

        foreach (string name in locations
            .Where(n => rules[n].Count > 1))
        {
            if (bestSelection != null &&
                bestSelection.TryGetValue(name, out Rule? rule))
            {
                Console.WriteLine(rule.Original);
            }
        }
    }

    static void Search(List<string> locations, int index)
    {
        if (index == locations.Count)
        {
            combinationsChecked++;
            EvaluateCombination();
            return;
        }

        string name = locations[index];

        foreach (Rule rule in rules[name])
        {
            selected[name] = rule;
            Search(locations, index + 1);
        }

        selected.Remove(name);
    }

    static void EvaluateCombination()
    {
        var memo = new Dictionary<string, Point>();
        var visiting = new HashSet<string>();

        try
        {
            Point shovel = Resolve(
                "SHOVEL", selected, memo, visiting);

            int score = 0;

            foreach (string name in memo.Keys.ToList())
            {
                foreach (Rule rule in rules[name])
                {
                    if (RuleMatches(rule, memo))
                        score++;
                }
            }

            if (score > bestScore)
            {
                bestScore = score;

                bestCoordinates =
                    new Dictionary<string, Point>(memo);

                bestSelection =
                    new Dictionary<string, Rule>(selected);

                bestShovelPoints.Clear();
                bestShovelPoints.Add(shovel);
            }
            else if (score == bestScore)
            {
                bestShovelPoints.Add(shovel);
            }
        }
        catch (InvalidOperationException)
        {
            // Missing or circular dependency.
        }
    }

    static Point Resolve(
        string name,
        Dictionary<string, Rule> chosen,
        Dictionary<string, Point> memo,
        HashSet<string> visiting)
    {
        if (memo.TryGetValue(name, out Point cached))
            return cached;

        if (!chosen.TryGetValue(name, out Rule? rule))
        {
            throw new InvalidOperationException(
                $"Missing dependency: {name}");
        }

        if (!visiting.Add(name))
        {
            throw new InvalidOperationException(
                $"Circular dependency: {name}");
        }

        try
        {
            Point result;

            switch (rule.Type)
            {
                case RuleType.Constant:

                    result = rule.Value;
                    break;

                case RuleType.Offset:

                    result = Resolve(
                        rule.Source1, chosen, memo, visiting)
                        + rule.Value;

                    break;

                case RuleType.Midpoint:

                    Point first = Resolve(
                        rule.Source1, chosen, memo, visiting);

                    Point second = Resolve(
                        rule.Source2, chosen, memo, visiting);

                    result = (first + second) / 2;

                    break;

                default:
                    throw new InvalidOperationException();
            }

            memo[name] = result;
            return result;
        }
        finally
        {
            visiting.Remove(name);
        }
    }

    static bool RuleMatches(
        Rule rule,
        Dictionary<string, Point> coordinates)
    {
        if (!coordinates.TryGetValue(
            rule.Name, out Point actual))
            return false;

        Point expected;

        switch (rule.Type)
        {
            case RuleType.Constant:

                expected = rule.Value;
                break;

            case RuleType.Offset:

                if (!coordinates.TryGetValue(
                    rule.Source1, out Point source))
                    return false;

                expected = source + rule.Value;
                break;

            case RuleType.Midpoint:

                if (!coordinates.TryGetValue(
                    rule.Source1, out Point first))
                    return false;

                if (!coordinates.TryGetValue(
                    rule.Source2, out Point second))
                    return false;

                expected = (first + second) / 2;
                break;

            default:
                return false;
        }

        return actual == expected;
    }

    // =====================================================
    // PART 2: SYMBOLIC EQUATION REPRESENTATION
    // =====================================================

    class Equation
    {
        public Dictionary<string, Fraction> Terms = new();

        public Point Constant;

        public void Add(string name, Fraction coefficient)
        {
            if (!Terms.ContainsKey(name))
                Terms[name] = 0;

            Terms[name] += coefficient;

            if (Terms[name].IsZero)
                Terms.Remove(name);
        }

        public Equation Copy()
        {
            return new Equation
            {
                Terms = new Dictionary<string, Fraction>(Terms),
                Constant = Constant
            };
        }

        // Divide the entire equation by a coefficient.
        public void Divide(Fraction factor)
        {
            foreach (string key in Terms.Keys.ToList())
            {
                Terms[key] /= factor;
            }

            Constant /= factor;
        }

        // Subtract factor * another equation.
        public void Subtract(Equation other, Fraction factor)
        {
            foreach (var term in other.Terms)
            {
                Add(term.Key, -(term.Value * factor));
            }

            Constant -= other.Constant * factor;
        }
    }

    // Convert a location instruction into:
    //
    // coefficient1 * A + coefficient2 * B = (x,y)
    static Equation BuildEquation(Rule rule)
    {
        var equation = new Equation();

        switch (rule.Type)
        {
            case RuleType.Constant:

                equation.Add(rule.Name, 1);
                equation.Constant = rule.Value;
                break;

            case RuleType.Offset:

                // B = A + offset
                // B - A = offset

                equation.Add(rule.Name, 1);
                equation.Add(rule.Source1, -1);

                equation.Constant = rule.Value;
                break;

            case RuleType.Midpoint:

                // C = (A+B)/2
                // 2C - A - B = 0

                equation.Add(rule.Name, 2);
                equation.Add(rule.Source1, -1);
                equation.Add(rule.Source2, -1);

                equation.Constant = new Point(0, 0);
                break;
        }

        return equation;
    }

    // =====================================================
    // PART 3: SYMBOLIC ELIMINATION
    // =====================================================

    static void SolveX()
    {
        Console.WriteLine("SOLVING X USING SYMBOLIC ALGEBRA");
        Console.WriteLine("--------------------------------");

        if (bestCoordinates == null)
        {
            Console.WriteLine(
                "SHOVEL must be solved before X.");
            return;
        }

        var equations = new List<Equation>();

        // Include instructions outside the SHOVEL dependency
        // graph. These may contain duplicate definitions and
        // algebraic relationships needed to determine X.
        //
        // Exclude alternative definitions within the SHOVEL
        // graph because some may contradict the selected path.
        foreach (var entry in rules)
        {
            if (relevant.Contains(entry.Key))
                continue;

            foreach (Rule rule in entry.Value)
            {
                equations.Add(BuildEquation(rule));
            }
        }

        // Add known coordinates from the selected SHOVEL path.
        foreach (var entry in bestCoordinates)
        {
            var equation = new Equation();

            equation.Add(entry.Key, 1);
            equation.Constant = entry.Value;

            equations.Add(equation);
        }

        Console.WriteLine(
            $"Equations used: {equations.Count}");

        Console.WriteLine(
            $"Known SHOVEL locations: {bestCoordinates.Count}");

        Console.WriteLine();

        // Perform exact symbolic elimination.
        bool consistent = Eliminate(equations);

        if (!consistent)
        {
            Console.WriteLine(
                "The equations contain contradictory instructions.");

            Console.WriteLine(
                "X cannot be uniquely determined from " +
                "the complete equation set.");

            return;
        }

        // Find the reduced equation containing X.
        Equation? xEquation = equations.FirstOrDefault(
            e => e.Terms.ContainsKey("X"));

        if (xEquation == null)
        {
            Console.WriteLine(
                "No equation determines X.");

            return;
        }

        // A unique X requires an equation containing
        // only X after elimination.
        if (xEquation.Terms.Count == 1)
        {
            Fraction coefficient = xEquation.Terms["X"];

            Point result = xEquation.Constant / coefficient;

            Console.WriteLine("X COORDINATES");
            Console.WriteLine("-------------");
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine(
                "X is not uniquely determined.");

            Console.WriteLine(
                "The remaining equation contains " +
                "unresolved variables:");

            foreach (var term in xEquation.Terms)
            {
                Console.WriteLine(
                    $"{term.Value} * {term.Key}");
            }

            Console.WriteLine(
                $"= {xEquation.Constant}");
        }
    }

    // Sparse Gaussian elimination using exact fractions.
    //
    // The equations are reduced so that variables are
    // eliminated wherever possible.
    //
    // No external matrix library is required.
    static bool Eliminate(List<Equation> equations)
    {
        // Collect every variable appearing in the equations.
        var variables = equations
            .SelectMany(e => e.Terms.Keys)
            .Distinct()
            .OrderBy(x => x == "X" ? 1 : 0)
            .ThenBy(x => x)
            .ToList();

        int pivotRow = 0;

        foreach (string variable in variables)
        {
            // Find a row containing this variable.
            int found = -1;

            for (int r = pivotRow; r < equations.Count; r++)
            {
                if (equations[r].Terms.TryGetValue(
                    variable, out Fraction value) &&
                    !value.IsZero)
                {
                    found = r;
                    break;
                }
            }

            if (found == -1)
                continue;

            // Move the pivot equation into position.
            (equations[pivotRow], equations[found]) =
                (equations[found], equations[pivotRow]);

            Equation pivot = equations[pivotRow];

            Fraction pivotValue = pivot.Terms[variable];

            // Normalize the pivot coefficient to 1.
            pivot.Divide(pivotValue);

            // Eliminate this variable from every other row.
            for (int r = 0; r < equations.Count; r++)
            {
                if (r == pivotRow)
                    continue;

                if (!equations[r].Terms.TryGetValue(
                    variable, out Fraction factor))
                    continue;

                if (factor.IsZero)
                    continue;

                equations[r].Subtract(pivot, factor);
            }

            pivotRow++;

            if (pivotRow >= equations.Count)
                break;
        }

        // Check for contradictions:
        //
        // 0 = nonzero coordinate vector
        foreach (Equation equation in equations)
        {
            if (equation.Terms.Count == 0)
            {
                if (!equation.Constant.X.IsZero ||
                    !equation.Constant.Y.IsZero)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
