using System;

namespace CSharpAdvancedExercises
{
    // Create a delegate that accepts distance and returns the delivery cost
    public delegate double DeliveryCharge(double distance);

    class Program
    {
        // Named methods for delivery types
        static double StandardDelivery(double distance) => distance * 10;
        static double ExpressDelivery(double distance) => distance * 20;
        static double PremiumDelivery(double distance) => distance * 30;

        // 1. Method that accepts distance, delivery type, and a delegate
        static void CalculateDelivery(string deliveryType, double distance, DeliveryCharge chargeMethod)
        {
            double cost = chargeMethod(distance);
            Console.WriteLine($"   {deliveryType}: ₹{cost}");
        }

        static void Main(string[] args)
        {
            double distance = 25;

            // 2. Calculate delivery charges for 25 km using named methods
            Console.WriteLine($"Delivery charges for {distance} km (Using Named Methods):");
            CalculateDelivery("Standard", distance, StandardDelivery);
            CalculateDelivery("Express", distance, ExpressDelivery);
            CalculateDelivery("Premium", distance, PremiumDelivery);

            Console.WriteLine();

            // 3. Replace the calculation methods with lambda expressions
            // 4. Display the delivery type and calculated charge
            Console.WriteLine($"Delivery charges for {distance} km (Using Lambda Expressions):");
            CalculateDelivery("Standard", distance, d => d * 10);
            CalculateDelivery("Express", distance, d => d * 20);
            CalculateDelivery("Premium", distance, d => d * 30);
        }
    }
}