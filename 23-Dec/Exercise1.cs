using System;
using System.Collections.Generic;

namespace CollectionsExercises
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }

        public Product(int id, string name, double price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Price: {Price} | Quantity: {Quantity}";
        }
    }

    public class InventoryManager
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product product)
        {
            if (product == null)
            {
                Console.WriteLine("Cannot add a null product.");
                return;
            }

            if (FindProductById(product.Id) != null)
            {
                Console.WriteLine($"Error: A product with ID {product.Id} already exists. Duplicate not added.");
                return;
            }

            products.Add(product);
            Console.WriteLine($"Added product: {product}");
        }

        public Product FindProductById(int id)
        {
            foreach (Product p in products)
            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            return null;
        }

        public void SearchProduct(int id)
        {
            Product found = FindProductById(id);
            if (found != null)
            {
                Console.WriteLine($"Found product -> {found}");
            }
            else
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
        }

        public void UpdateQuantity(int id, int newQuantity)
        {
            if (newQuantity < 0)
            {
                Console.WriteLine("Quantity cannot be negative.");
                return;
            }

            Product found = FindProductById(id);
            if (found == null)
            {
                Console.WriteLine($"Cannot update quantity: Product with ID {id} not found.");
                return;
            }

            int oldQuantity = found.Quantity;
            found.Quantity = newQuantity;
            Console.WriteLine($"Updated '{found.Name}' (ID {id}) quantity from {oldQuantity} to {newQuantity}.");
        }

        public void RemoveProductById(int id)
        {
            Product found = FindProductById(id);
            if (found == null)
            {
                Console.WriteLine($"Cannot remove: Product with ID {id} not found.");
                return;
            }

            products.Remove(found);
            Console.WriteLine($"Removed product: {found.Name} (ID {id}).");
        }

        public void DisplayLowStock(int threshold = 5)
        {
            Console.WriteLine($"\n--- Products with quantity below {threshold} ---");
            bool anyFound = false;

            foreach (Product p in products)
            {
                if (p.Quantity < threshold)
                {
                    Console.WriteLine(p);
                    anyFound = true;
                }
            }

            if (!anyFound)
            {
                Console.WriteLine("No low-stock products found.");
            }
        }

        public double CalculateTotalInventoryValue()
        {
            double totalValue = 0;
            foreach (Product p in products)
            {
                totalValue += p.Price * p.Quantity;
            }
            return totalValue;
        }

        public void DisplayMostExpensiveProduct()
        {
            Console.WriteLine("\n--- Most Expensive Product ---");
            if (products.Count == 0)
            {
                Console.WriteLine("Inventory is empty.");
                return;
            }

            Product mostExpensive = products[0];
            foreach (Product p in products)
            {
                if (p.Price > mostExpensive.Price)
                {
                    mostExpensive = p;
                }
            }

            Console.WriteLine(mostExpensive);
        }

        public void DisplayAllProducts()
        {
            Console.WriteLine("\n--- Current Inventory ---");
            if (products.Count == 0)
            {
                Console.WriteLine("No products in inventory.");
                return;
            }

            foreach (Product p in products)
            {
                Console.WriteLine(p);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            InventoryManager inventory = new InventoryManager();

            // Initialize with the required products
            inventory.AddProduct(new Product(101, "Laptop", 55000, 10));
            inventory.AddProduct(new Product(102, "Mouse", 800, 25));
            inventory.AddProduct(new Product(103, "Keyboard", 1500, 15));
            inventory.AddProduct(new Product(104, "Monitor", 12000, 3));
            inventory.AddProduct(new Product(105, "Webcam", 3000, 2));

            Console.WriteLine("\n--- Testing Operations ---");

            // 1. Add a new product (unique + duplicate check)
            inventory.AddProduct(new Product(106, "Headset", 2200, 8));
            inventory.AddProduct(new Product(101, "Duplicate Laptop", 50000, 1));

            // 2. Search for a product by ID
            inventory.SearchProduct(103);
            inventory.SearchProduct(999);

            // 3. Update quantity
            inventory.UpdateQuantity(105, 6);
            inventory.UpdateQuantity(999, 10);

            // 4. Remove a product by ID
            inventory.RemoveProductById(102);
            inventory.RemoveProductById(999);

            // 5. Display products with quantity below 5
            inventory.DisplayLowStock(5);

            // 6. Total inventory value
            double totalValue = inventory.CalculateTotalInventoryValue();
            Console.WriteLine($"\nTotal Inventory Value: {totalValue}");

            // 7. Most expensive product
            inventory.DisplayMostExpensiveProduct();

            // Final state
            inventory.DisplayAllProducts();
        }
    }
}