using System;
using System.Collections.Generic;

class Program
{
	static void Main()
	{
		var items = new List<string> { "Apple", "Banana", "Orange" };

		Console.Write("Enter an item to remove: ");
		string? itemToRemove = Console.ReadLine();

		if (itemToRemove != null && items.Remove(itemToRemove))
			Console.WriteLine("Item removed.");
		else
			Console.WriteLine("Item not found.");

		Console.WriteLine("Remaining items: " + string.Join(", ", items));
	}
}
