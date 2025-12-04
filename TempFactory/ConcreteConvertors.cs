namespace TempFactory
{
    public enum Scale { C, F }

    public interface ITemperatureConverter
    {
        double Convert(double value);
    }

    public sealed class CelsiusToFahrenheit : ITemperatureConverter
    {
        public double Convert(double value) => (value * 9.0 / 5.0) + 32.0;
    }

    public sealed class CelsiusToKelvin : ITemperatureConverter
    {
        public double Convert(double value) => value + 273.15;
    }

    public sealed class FahrenheitToCelsius : ITemperatureConverter
    {
        public double Convert(double value) => (value - 32.0) * 5.0 / 9.0;
    }

    public sealed class FahrenheitToKelvin : ITemperatureConverter
    {
        public double Convert(double value) => ((value - 32.0) * 5.0 / 9.0) + 273.15;
    }


    public static class TemperatureConverterFactory
    {
        // Only (C -> F/K) and (F -> C/K)
        public static ITemperatureConverter Create(Scale from, char to)
        {
            to = char.ToUpperInvariant(to);

            return (from, to) switch
            {
                (Scale.C, 'F') => new CelsiusToFahrenheit(),
                (Scale.C, 'K') => new CelsiusToKelvin(),
                (Scale.F, 'C') => new FahrenheitToCelsius(),
                (Scale.F, 'K') => new FahrenheitToKelvin(),
                _ => throw new ArgumentException("Unsupported conversion. Use C->F/K or F->C/K.")
            };
        }
    }
}