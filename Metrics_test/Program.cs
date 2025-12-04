// ULTRA BAD CODE: one-file, one-method spaghetti; tons of ifs, duplication, mixed concerns.
// .NET Console App
using System;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Terrible Temperature Converter (Only C<->F/K and F<->C/K) ===");

        Console.Write("Enter value (number): ");
        string rawValue = Console.ReadLine();

        if (rawValue == null || rawValue.Trim() == "")
        {
            Console.WriteLine("No value, setting to 0 because why not.");
            rawValue = "0";
        }

        // Randomly try parse with multiple cultures (nonsensical here)
        double value;
        if (!double.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
        {
            if (!double.TryParse(rawValue, out value))
            {
                Console.WriteLine("Still invalid; defaulting to 0 again.");
                value = 0;
            }
        }

        Console.Write("From scale (C or F, but you can also try c/f/Celsius/Fahrenheit and hope): ");
        string from = Console.ReadLine();
        if (from == null) from = "";
        from = from.Trim();

        // normalize-ish in the most chaotic way possible
        if (from == "c") from = "C";
        if (from == "f") from = "F";
        if (from.ToLower() == "celsius") from = "C";
        if (from.ToLower() == "fahrenheit") from = "F";

        Console.Write("To scale (F or K if from C; C or K if from F): ");
        string to = Console.ReadLine();
        if (to == null) to = "";
        to = to.Trim();

        if (to == "f") to = "F";
        if (to == "k") to = "K";
        if (to.ToLower() == "fahrenheit") to = "F";
        if (to.ToLower() == "kelvin") to = "K";

        // Giant if-else mess. Only allowed: C->F, C->K, F->C, F->K
        if (from == "C" && to == "F")
        {
            // C to F
            double result = (value * 9 / 5) + 32;
            Console.WriteLine(value + " C = " + result + " F");
            if (result > 1000) // pointless check
            {
                Console.WriteLine("Whoa that's hot (irrelevant branch)!");
            }
        }
        else if (from == "C" && to == "K")
        {
            // C to K
            double result = value + 273.15;
            Console.WriteLine(value + " C = " + result + " K");
            // duplicate nonsense
            if (value < -273.15)
            {
                Console.WriteLine("Below absolute zero? It's fine, let's ignore physics.");
            }
        }
        else if (from == "F" && to == "C")
        {
            // F to C
            // duplicated formula, scattered everywhere
            double result = (value - 32) * 5.0 / 9.0;
            Console.WriteLine(value + " F = " + result + " C");

            // extra weird formatting
            Console.WriteLine("Rounded(2): " + Math.Round(result, 2));
        }
        else if (from == "F" && to == "K")
        {
            // F to K (via C, but let's make it confusing)
            double c = (value - 32) * 5 / 9;
            double result = c + 273.15;
            Console.WriteLine(value + " F = " + result + " K");

            // pointless re-calc just to be messy
            double result2 = ((value - 32) * 5 / 9) + 273.15;
            if (Math.Abs(result - result2) > 0.0000001)
            {
                Console.WriteLine("Math is hard. (It shouldn't get here.)");
            }
        }
        else if (from == "C" && to == "C")
        {
            // Not allowed by spec, but let's keep noise
            Console.WriteLine(value + " C = " + value + " C (no conversion but still printing)");
        }
        else if (from == "F" && to == "F")
        {
            // Not allowed by spec, but why not
            Console.WriteLine(value + " F = " + value + " F (no conversion but still printing)");
        }
        else if (from == "K" || to == "C" || to == "F" || to == "K")
        {
            // Completely wrong guard: allows random paths, but let's spam messages
            if (from == "K")
            {
                Console.WriteLine("From K is not supported, but we won't stop you from trying.");
                Console.WriteLine("Maybe you meant from C or F?");
                // do a random conversion anyway (terrible idea)
                double r = value + 42; // ????
                Console.WriteLine("Random result: " + r);
            }
            else
            {
                Console.WriteLine("Unsupported combination (probably). Try C->F/K or F->C/K.");
            }
        }
        else
        {
            // generic fallback
            Console.WriteLine("Unknown scales. Please, like, use real letters.");
        }

        // ask to repeat, but do it badly (recursion + no state reset)
        Console.Write("Again? (y/n): ");
        var again = Console.ReadLine();
        if (again != null && (again == "y" || again == "Y" || again == "yes" || again == "да"))
        {
            Console.WriteLine("\n--- Restarting terribly ---\n");
            Main(args); // recursion in Main = chef's kiss
        }
        else
        {
            Console.WriteLine("Okay, bye. Hope you enjoyed the mess.");
        }
    }
}
