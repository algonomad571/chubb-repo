using System;

namespace CSharpAdvancedExercises
{
    public class TemperatureSensor
    {
        public double Temperature { get; private set; }

        // Event raised whenever the temperature exceeds 40°C
        public event Action<double> TemperatureExceeded;

        public void UpdateTemperature(double newTemperature)
        {
            Temperature = newTemperature;
            Console.WriteLine($"\nTemperature updated to: {Temperature}°C");

            if (Temperature > 40)
            {
                // Raise the event if there are any subscribers
                TemperatureExceeded?.Invoke(Temperature);
            }
        }
    }

    class Program
    {
        // 1. Subscriber method: SendAlert()
        static void SendAlert(double temperature)
        {
            Console.WriteLine($"   [ALERT] Warning! Temperature exceeded safe limit: {temperature}°C");
        }

        // 2. Subscriber method: LogTemperature()
        static void LogTemperature(double temperature)
        {
            Console.WriteLine($"   [LOG] Recorded high temperature: {temperature}°C");
        }

        static void Main(string[] args)
        {
            TemperatureSensor sensor = new TemperatureSensor();

            // 3. Subscribe both methods to the event
            sensor.TemperatureExceeded += SendAlert;
            sensor.TemperatureExceeded += LogTemperature;

            // 4. Test using temperatures 30, 38, 42, and 45
            Console.WriteLine("=== Testing with both subscribers attached ===");
            sensor.UpdateTemperature(30);
            sensor.UpdateTemperature(38);
            sensor.UpdateTemperature(42);
            sensor.UpdateTemperature(45);

            // 5. Unsubscribe SendAlert()
            Console.WriteLine("\n=== Unsubscribing SendAlert() ===");
            sensor.TemperatureExceeded -= SendAlert;

            // 6. Update the temperature to 50 and observe the difference
            sensor.UpdateTemperature(50);
        }
    }
}