//Exercise 3: Shopping Cart

class Program7
{
    public void Run()
    {
        Console.WriteLine("Welcome to Shopping Cart");

        // Dictionary to store item name and price as key-value pair
        Dictionary<string, double> cart = new Dictionary<string, double>();

        Console.Write("How many items do you want to enter? (or type 'exit' to quit): ");
        string countInput = Console.ReadLine();
        if (IsExit(countInput)) return;

        if (!int.TryParse(countInput, out int count) || count <= 0)
        {
            Console.WriteLine("Invalid number of items.");
            return;
        }

        // Adding items to the cart
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nEnter item {i + 1} name (or 'exit' to quit): ");
            string itemName = Console.ReadLine();
            if (IsExit(itemName)) return;

            Console.WriteLine($"Enter item {i + 1} price (or 'exit' to quit): ");
            string priceInput = Console.ReadLine();
            if (IsExit(priceInput)) return;

            if (!double.TryParse(priceInput, out double price) || price < 0)
            {
                Console.WriteLine("Invalid price.");
                i--; // Repeat current item
                continue;
            }

            cart[itemName] = price; // add/update item in cart
        }

        // Viewing all items and prices in cart
        Console.WriteLine("\nItems in your cart:");
        foreach (var item in cart)
        {
            Console.WriteLine($"- {item.Key}: Rs.{item.Value}");
        }

        // Calculating total cost of items
        double total = 0;
        foreach (var item in cart)
        {
            total += item.Value;
        }
        Console.WriteLine($"\nTotal cost of all items: Rs.{total}");

        // Applying discount
        Console.Write("Enter discount percentage (or 'exit' to quit): ");
        string discountInput = Console.ReadLine();
        if (IsExit(discountInput)) return;

        if (!double.TryParse(discountInput, out double discount) || discount < 0 || discount > 100)
        {
            Console.WriteLine("Invalid discount.");
            return;
        }

        double finalPrice = total - (discount * total / 100);
        Console.WriteLine($"Price after discount: Rs.{Math.Round(finalPrice, 2)}");

        // Update cart functionality
        Console.WriteLine("\nDo you want to update any item price? (yes/no)");
        string updateChoice = Console.ReadLine()?.Trim().ToLower();
        if (updateChoice == "yes")
        {
            while (true)
            {
                Console.Write("Enter the item name to update (or 'exit' to quit): ");
                string updateItem = Console.ReadLine();
                if (IsExit(updateItem)) return;

                if (!cart.ContainsKey(updateItem))
                {
                    Console.WriteLine("Item not found in cart.");
                    continue;
                }

                Console.Write($"Enter the new price for {updateItem}: ");
                string newPriceInput = Console.ReadLine();
                if (IsExit(newPriceInput)) return;

                if (!double.TryParse(newPriceInput, out double newPrice) || newPrice < 0)
                {
                    Console.WriteLine("Invalid price.");
                    continue;
                }

                cart[updateItem] = newPrice; // update price
                Console.WriteLine($"Updated {updateItem} to Rs.{newPrice}");

                Console.Write("Do you want to update another item? (yes/no): ");
                string another = Console.ReadLine()?.Trim().ToLower();
                if (another != "yes") break;
            }

            // Recalculate total and show updated total after discount
            double updatedTotal = 0;
            foreach (var item in cart)
            {
                updatedTotal += item.Value;
            }
            double updatedFinalPrice = updatedTotal - (discount * updatedTotal / 100);
            Console.WriteLine($"\nUpdated total after discount: Rs.{Math.Round(updatedFinalPrice, 2)}");
        }

        Console.WriteLine("\nThank you for using the Shopping Cart.");
    }

    // Exit checker helper method
    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}