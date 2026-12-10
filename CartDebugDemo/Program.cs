namespace CartDebugDemo;

public static class Program
{
    public static void Main()
    {
        var shirt = new CartItem("Shirt", 10m, 1);
        var twoShirts = new CartItem("Shirt", 10m, 2);
        var threeShirts = new CartItem("Shirt", 10m, 3);
        var hat = new CartItem("Hat", 5m, 1);

        RunExample("One shirt", 10m, shirt);
        RunExample("Full cart", 25m, twoShirts, hat);
        RunExample("Reduced cart", 20m, twoShirts);
        RunExample("Three shirts", 30m, threeShirts);
    }

    private static void RunExample(string name, decimal expected, params CartItem[] items)
    {
        decimal actual = CalculateSubtotal(items);
        string result = actual == expected ? "PASS" : "FAIL";
        Console.WriteLine($"{name}: expected ${expected}, actual ${actual} -> {result}");
    }

    private static decimal CalculateSubtotal(IEnumerable<CartItem> items)
    {
        decimal subtotal = 0m;
        foreach (CartItem item in items)
        {
            decimal lineTotal = CalculateLineTotal(item);
            subtotal += lineTotal;
        }

        return subtotal;
    }

    private static decimal CalculateLineTotal(CartItem item)
    {
        int quantity = item.Quantity;
        decimal unitPrice = item.UnitPrice;

        return unitPrice; // Intentional bug: ignores quantity.
    }
}

public record CartItem(string Name, decimal UnitPrice, int Quantity);
