using System.Globalization;
using OrderManagement.Models;
using OrderManagement.Services;

var orderService = new OrderService(new PercentageOrderPricing(), new PendingOrderStatusPolicy());

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Order Management");
    Console.WriteLine("1. Create an order");
    Console.WriteLine("2. Display all orders");
    Console.WriteLine("3. Search for an order by ID");
    Console.WriteLine("4. Cancel an order");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Update order status");
    Console.Write("Choose an option: ");

    string? choice = Console.ReadLine();
    if (choice is null)
    {
        Console.WriteLine("\nInput closed. Exiting.");
        break;
    }

    switch (choice.Trim())
    {
        case "1":
            if (!orderService.HasAvailableOrderId)
            {
                Console.WriteLine("No more order IDs are available.");
                break;
            }

            string? customerName = ReadRequiredText("Customer name: ");
            if (customerName is null) return;
            string? productName = ReadRequiredText("Product name: ");
            if (productName is null) return;
            int? quantity = ReadPositiveInt("Quantity: ");
            if (quantity is null) return;
            decimal? unitPrice = ReadPrice();
            if (unitPrice is null) return;
            ICustomerDiscountStrategy? discountStrategy = ReadCustomerType();
            if (discountStrategy is null) return;
            decimal? discountPercent = ReadDiscount();
            if (discountPercent is null) return;

            Order order;
            try
            {
                if (!orderService.TryCreateOrder(customerName, productName, quantity.Value,
                    unitPrice.Value, discountPercent.Value, discountStrategy, out order))
                {
                    Console.WriteLine($"Order ID {order.OrderID} already exists. Order was not created.");
                    break;
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("Order total is too large. Order was not created.");
                break;
            }

            Console.WriteLine($"Order {order.OrderID} created.");
            break;

        case "2":
            if (orderService.Orders.Count == 0)
                Console.WriteLine("No orders found.");
            else
                foreach (Order currentOrder in orderService.Orders)
                    DisplayOrder(currentOrder);
            break;

        case "3":
            int? searchId = ReadPositiveInt("Order ID to search: ");
            if (searchId is null) return;
            Order? foundOrder = orderService.FindOrder(searchId.Value);
            if (foundOrder is null)
                Console.WriteLine($"Order {searchId} not found.");
            else
                DisplayOrder(foundOrder);
            break;

        case "4":
            int? cancelId = ReadPositiveInt("Order ID to cancel: ");
            if (cancelId is null) return;
            Order? orderToCancel = orderService.FindOrder(cancelId.Value);
            if (orderToCancel is null)
                Console.WriteLine($"Order {cancelId} not found.");
            else
                UpdateStatus(orderService, orderToCancel, OrderStatus.Cancelled);
            break;

        case "5":
            Console.WriteLine("Goodbye.");
            return;

        case "6":
            int? statusId = ReadPositiveInt("Order ID to update: ");
            if (statusId is null) return;
            Order? orderToUpdate = orderService.FindOrder(statusId.Value);
            if (orderToUpdate is null)
            {
                Console.WriteLine($"Order {statusId} not found.");
                break;
            }
            Console.Write("New status (1. Completed, 2. Cancelled): ");
            string? statusChoice = Console.ReadLine();
            if (statusChoice is null)
            {
                Console.WriteLine("\nInput closed. Exiting.");
                return;
            }
            switch (statusChoice.Trim())
            {
                case "1": UpdateStatus(orderService, orderToUpdate, OrderStatus.Completed); break;
                case "2": UpdateStatus(orderService, orderToUpdate, OrderStatus.Cancelled); break;
                default: Console.WriteLine("Invalid status. Choose 1 or 2."); break;
            }
            break;

        default:
            Console.WriteLine("Invalid option. Choose a number from 1 to 6.");
            break;
    }
}

static string? ReadRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (value is null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            return null;
        }

        value = value.Trim();
        if (value.Length > 0)
            return value;
        Console.WriteLine("This field cannot be empty.");
    }
}

static int? ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            return null;
        }

        if (int.TryParse(input, out int value) && value > 0)
            return value;
        Console.WriteLine("Enter a positive whole number.");
    }
}

static decimal? ReadPrice()
{
    while (true)
    {
        Console.Write("Unit price: ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            return null;
        }

        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) && price >= 0)
            return price;
        Console.WriteLine("Enter a non-negative price.");
    }
}

static ICustomerDiscountStrategy? ReadCustomerType()
{
    while (true)
    {
        Console.Write("Customer type (1. Regular, 2. Premium, 3. Corporate; Enter for Regular): ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            return null;
        }

        switch (input.Trim())
        {
            case "": case "1": return new RegularCustomerDiscount();
            case "2": return new PremiumCustomerDiscount();
            case "3": return new CorporateCustomerDiscount();
            default: Console.WriteLine("Choose 1, 2, or 3 for the customer type."); break;
        }
    }
}

static decimal? ReadDiscount()
{
    while (true)
    {
        Console.Write("Additional discount percentage (0-100, Enter for 0; combined maximum 100%): ");
        string? input = Console.ReadLine();
        if (input is null)
        {
            Console.WriteLine("\nInput closed. Exiting.");
            return null;
        }

        if (string.IsNullOrWhiteSpace(input))
            return 0m;
        if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal discount)
            && discount >= 0 && discount <= 100)
            return discount;
        Console.WriteLine("Enter a discount percentage from 0 to 100.");
    }
}

static void UpdateStatus(OrderService service, Order order, OrderStatus newStatus)
{
    if (!service.TryUpdateStatus(order, newStatus))
    {
        Console.WriteLine($"Order {order.OrderID} is {order.Status} and cannot change status.");
        return;
    }

    Console.WriteLine($"Order {order.OrderID} {newStatus.ToString().ToLowerInvariant()}.");
}

static void DisplayOrder(Order order)
{
    Console.WriteLine($"Order ID: {order.OrderID}");
    Console.WriteLine($"Customer: {order.CustomerName}");
    Console.WriteLine($"Customer type: {order.CustomerType}");
    Console.WriteLine($"Product: {order.ProductName}");
    Console.WriteLine($"Quantity: {order.Quantity}");
    Console.WriteLine($"Unit price: {order.UnitPrice}");
    Console.WriteLine($"Subtotal: {order.Subtotal:F2}");
    Console.WriteLine($"Customer discount: {order.CustomerDiscountPercent}%");
    Console.WriteLine($"Additional discount: {order.CustomDiscountPercent}%");
    Console.WriteLine($"Discount: {order.DiscountPercent}% ({order.DiscountAmount:F2})");
    Console.WriteLine($"Total: {order.Total:F2}");
    Console.WriteLine($"Status: {order.Status}");
    Console.WriteLine();
}

