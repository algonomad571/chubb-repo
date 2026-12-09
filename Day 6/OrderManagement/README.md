# Order management

From the parent directory, run the console application with:

```powershell
dotnet run --project OrderManagement\OrderManagement.csproj
```

Choose a customer type when creating an order: regular (0%), premium (10%),
or corporate (15%). The optional additional percentage is added to the customer
discount, capped at 100%. The subtotal and combined discount amount are each
rounded to two decimal places, with midpoints rounded away from zero.

Orders are kept in memory and are lost when the application exits.
