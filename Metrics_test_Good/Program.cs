using static System.Formats.Asn1.AsnWriter;
using TempFactory;

internal class Program
{
    static void Main()
    {
        Console.Write("Value: ");
        if (!double.TryParse(Console.ReadLine(), out var value))
        {
            Console.WriteLine("Invalid number.");
            return;
        }

        Console.Write("From (C/F): ");
        var fromStr = Console.ReadLine()?.Trim().ToUpperInvariant();
        if (fromStr is not ("C" or "F"))
        {
            Console.WriteLine("Use C or F.");
            return;
        }
        var from = fromStr == "C" ? Scale.C : Scale.F;

        Console.Write("To (F/K if from C; C/K if from F): ");
        var toStr = Console.ReadLine()?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(toStr) || toStr!.Length != 1)
        {
            Console.WriteLine("Target must be a single letter (C/F/K).");
            return;
        }

        try
        {
            var converter = TemperatureConverterFactory.Create(from, toStr[0]);
            var result = converter.Convert(value);
            Console.WriteLine($"Result: {result} {toStr}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}