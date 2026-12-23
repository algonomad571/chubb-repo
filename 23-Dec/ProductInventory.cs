using System;
using System.Collections.Generic;
using System.Linq;

namespace CSharpAdvancedExercises
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Category: {Category}, Price: {Price}, Quantity: {Quantity}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>
            {
                new Product { Id = 101, Name = "Laptop", Category = "Electronics", Price = 55000, Quantity = 10 },
                new Product { Id = 102, Name = "Mouse", Category = "Accessories", Price = 800, Quantity = 20 },
                new Product { Id = 103, Name = "Keyboard", Category = "Accessories", Price = 1500, Quantity = 15 },
                new Product { Id = 104, Name = "Monitor", Category = "Electronics", Price = 12000, Quantity = 5 },
                new Product { Id = 105, Name = "Webcam", Category = "Accessories", Price = 3000, Quantity = 3 },
                new Product { Id = 106, Name = "Tablet", Category = "Electronics", Price = 25000, Quantity = 8 }
            };

            // 1. Display products priced above 5000
            Console.WriteLine("1. Products priced above 5000:");
            var above5000 = products.Where(p => p.Price > 5000);
            foreach (var p in above5000)
            {
                Console.WriteLine($"   {p}");
            }

            // 2. Display only product names using Select()
            Console.WriteLine("\n2. Product Names:");
            var productNames = products.Select(p => p.Name);
            foreach (var name in productNames)
            {
                Console.WriteLine($"   {name}");
            }

            // 3. Sort products by price in descending order
            Console.WriteLine("\n3. Products sorted by price (descending):");
            var sortedByPrice = products.OrderByDescending(p => p.Price);
            foreach (var p in sortedByPrice)
            {
                Console.WriteLine($"   {p.Name} - {p.Price}");
            }

            // 4. Display the three most expensive products
            Console.WriteLine("\n4. Top 3 most expensive products:");
            var topThree = products.OrderByDescending(p => p.Price).Take(3);
            foreach (var p in topThree)
            {
                Console.WriteLine($"   {p.Name} - {p.Price}");
            }

            // 5. Group products by category
            Console.WriteLine("\n5. Products grouped by category:");
            var groupedByCategory = products.GroupBy(p => p.Category);
            foreach (var group in groupedByCategory)
            {
                Console.WriteLine($"   Category: {group.Key}");
                foreach (var p in group)
                {
                    Console.WriteLine($"      - {p.Name} (Price: {p.Price}, Qty: {p.Quantity})");
                }
            }

            // 6. Calculate the average product price
            decimal averagePrice = products.Average(p => p.Price);
            Console.WriteLine($"\n6. Average product price: {averagePrice:F2}");

            // 7. Calculate the total inventory value (Price * Quantity)
            decimal totalInventoryValue = products.Sum(p => p.Price * p.Quantity);
            Console.WriteLine($"\n7. Total inventory value: {totalInventoryValue}");

            // 8. Display products with quantity below 5
            Console.WriteLine("\n8. Products with quantity below 5:");
            var lowStock = products.Where(p => p.Quantity < 5);
            foreach (var p in lowStock)
            {
                Console.WriteLine($"   {p}");
            }
        }
    }
}