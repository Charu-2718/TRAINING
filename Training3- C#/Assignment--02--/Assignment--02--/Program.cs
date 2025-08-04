using BankSystem;
using GeometryShapes;
using Product_Inventory_management;

class Program
{
    static void Main()
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Title = "Hello Peeps!!";
        Console.Clear();

        Console.WriteLine("Enter your choice: ");
        Console.WriteLine("1. Bank Account Manager");
        Console.WriteLine("2. Shape Hierarchy");
        Console.WriteLine("3. Product Inventory System");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Invalid input.");
            return;
        }

        switch (choice)
        {
            case 1:
                Console.Write("Enter name for Account 1: ");
                string name1 = Console.ReadLine();

                Console.Write("Enter account type (Savings/Checking): ");
                string type1 = Console.ReadLine();

                Console.Write("Enter name for Account 2: ");
                string name2 = Console.ReadLine();

                Console.Write("Enter account type (Savings/Checking): ");
                string type2 = Console.ReadLine();

                BankAccount account1 = new BankAccount(name1, type1);
                BankAccount account2 = new BankAccount(name2, type2);

                account1.Log("Created Account 1");
                account2.Log("Created Account 2");

                Console.Write("Enter deposit amount for Account 1: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                {
                    account1.Deposit(depositAmount);
                    account1.Log($"Deposited {depositAmount} into Account 1");
                }

                Console.Write("Enter withdraw amount for Account 1: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                {
                    account1.Withdraw(withdrawAmount);
                    account1.Log($"Withdrew {withdrawAmount} from Account 1");
                }

                account1.CalculateInterest();
                account1.Log("Interest calculated and added.");

                Console.Write("Enter amount to transfer from Account 1 to Account 2: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal transferAmount))
                {
                    account1.TransferTo(account2, transferAmount);
                    account1.Log($"Transferred {transferAmount} from Account 1 to Account 2");
                }

                Console.WriteLine("\nAccount 1 Transaction History:");
                account1.ShowTransactionHistory();

                Console.WriteLine("\nAccount 2 Transaction History:");
                account2.ShowTransactionHistory();

                Console.Write("\nDo you want to update Account 1 holder name? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Console.Write("Enter new name for Account 1: ");
                    string newName = Console.ReadLine();
                    account1.UpdateAccountHolderName(newName);
                    account1.Log($"Account holder name updated to {newName}");

                    Console.WriteLine("\nUpdated Account 1 Statement:");
                    account1.PrintStatement();
                }

                Console.WriteLine("\nThank you for using the Bank System.");
                break;

            case 2:
                Console.WriteLine("Enter details for Circle:");
                Console.Write("Enter radius: ");
                double radius = double.Parse(Console.ReadLine());
                Shape circle = new Circle(radius);

                Console.WriteLine("\nEnter details for Rectangle:");
                Console.Write("Enter width: ");
                double width = double.Parse(Console.ReadLine());
                Console.Write("Enter height: ");
                double height = double.Parse(Console.ReadLine());
                Shape rectangle = new Rectangle(width, height);

                Console.WriteLine("\nEnter details for Triangle:");
                Console.Write("Enter side A: ");
                double sideA = double.Parse(Console.ReadLine());
                Console.Write("Enter side B: ");
                double sideB = double.Parse(Console.ReadLine());
                Console.Write("Enter side C: ");
                double sideC = double.Parse(Console.ReadLine());
                Shape triangle = new Triangle(sideA, sideB, sideC);

                Console.WriteLine("\nEnter details for Cube:");
                Console.Write("Enter side length: ");
                double cubeSide = double.Parse(Console.ReadLine());
                Shape cube = new Cube(cubeSide);

                Console.WriteLine("\n========= Shape Details =========");

                Console.WriteLine("------------------------");
                circle.DisplayInfo();

                Console.WriteLine("------------------------");
                rectangle.DisplayInfo();

                Console.WriteLine("------------------------");
                triangle.DisplayInfo();

                Console.WriteLine("------------------------");
                cube.DisplayInfo();
                break;

            case 3:
                IInventoryManager inventory = new Inventory();

                Console.Write("How many products do you want to add? ");
                int productCount = int.Parse(Console.ReadLine());

                for (int i = 0; i < productCount; i++)
                {
                    Console.Write($"Enter product name #{i + 1}: ");
                    string name = Console.ReadLine();

                    Console.Write($"Enter price for {name}: ");
                    decimal price = decimal.Parse(Console.ReadLine());

                    Console.Write($"Enter quantity for {name}: ");
                    int quantity = int.Parse(Console.ReadLine());

                    inventory.AddProduct(new Product(name, price, quantity));
                }

                inventory.ShowInventory();

                Console.Write("Enter product name to update: ");
                string updateName = Console.ReadLine();

                Console.Write("Enter new price: ");
                decimal newPrice = decimal.Parse(Console.ReadLine());

                Console.Write("Enter new quantity: ");
                int newQuantity = int.Parse(Console.ReadLine());

                inventory.UpdateProduct(updateName, newPrice, newQuantity);

                Console.Write("Enter product name to remove: ");
                string removeName = Console.ReadLine();
                inventory.RemoveProduct(removeName);

                inventory.ShowInventory();

                break;

            default:
                Console.WriteLine("Invalid option selected.");
                break;
        }
    }
}
