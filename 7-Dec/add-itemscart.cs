using System;
using System.Collections.Generic;

public sealed class ShoppingCart
{
	private readonly Dictionary<string, CartItem> _items =
		new Dictionary<string, CartItem>(StringComparer.OrdinalIgnoreCase);

	public IEnumerable<CartItem> Items => _items.Values;

	public void AddItem(string productId, string name, decimal unitPrice, int quantity = 1)
	{
		if (string.IsNullOrWhiteSpace(productId))
			throw new ArgumentException("Product ID is required.", nameof(productId));
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("Product name is required.", nameof(name));
		if (unitPrice < 0)
			throw new ArgumentOutOfRangeException(nameof(unitPrice), "Price cannot be negative.");
		if (quantity <= 0)
			throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

		if (_items.TryGetValue(productId, out CartItem existingItem))
		{
			existingItem.Quantity += quantity;
			return;
		}

		_items.Add(productId, new CartItem(productId, name, unitPrice, quantity));
	}
}

public sealed class CartItem
{
	public string ProductId { get; }
	public string Name { get; }
	public decimal UnitPrice { get; }
	public int Quantity { get; internal set; }
	public decimal TotalPrice => UnitPrice * Quantity;

	public CartItem(string productId, string name, decimal unitPrice, int quantity)
	{
		ProductId = productId;
		Name = name;
		UnitPrice = unitPrice;
		Quantity = quantity;
	}
}
