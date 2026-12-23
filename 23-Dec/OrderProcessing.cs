using System;

namespace CSharpAdvancedExercises
{
    // 3. Create a custom exception named InsufficientStockException
    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message)
        {
        }
    }

    public class Product
    {
        public int AvailableStock { get; private set; } = 20;

        public void PlaceOrder(string input)
        {
            Console.WriteLine($"\n--- Processing order input: \"{input}\" ---");

            try
            {
                // 1. Parse input (throws FormatException if input is not a valid number)
                int quantity = int.Parse(input);

                // 2. Throw ArgumentException if quantity is zero or negative
                if (quantity <= 0)
                {
                    throw new ArgumentException("Quantity must be greater than zero.");
                }

                // 4. Throw custom exception if requested quantity exceeds available stock
                if (quantity > AvailableStock)
                {
                    throw new InsufficientStockException(
                        $"Insufficient stock. Requested: {quantity}, Available: {AvailableStock}."
                    );
                }

                // 5. Reduce the stock when an order is successful
                AvailableStock -= quantity;
                Console.WriteLine($"Order successful! Purchased {quantity} unit(s). Remaining stock: {AvailableStock}.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error (FormatException): Please enter a valid numeric quantity.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error (ArgumentException): {ex.Message}");
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine($"Error (InsufficientStockException): {ex.Message}");
            }
            finally
            {
                // 6. Use a finally block to display "Order processing completed"
                Console.WriteLine("Order processing completed");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();

            // Test the program with quantities 5, -2, 50, 0, and "abc"
            string[] testInputs = { "5", "-2", "50", "0", "abc" };

            Console.WriteLine($"Initial stock: {product.AvailableStock} units");

            foreach (var input in testInputs)
            {
                product.PlaceOrder(input);
            }

            // Optional: interactive user input
            Console.Write("\nEnter a quantity to purchase: ");
            string userInput = Console.ReadLine();
            product.PlaceOrder(userInput);
        }
    }
}