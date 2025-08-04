class Program
{
    static void Main(string[] args)
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.Title = "Hello Peeps!!";
        Console.Clear();
        Console.WriteLine("Select an Exercise to Run:");
        Console.WriteLine("1. Personal Information Program");
        Console.WriteLine("12. Personal Information Program");
        Console.WriteLine("2. Text Manipulation Challenge");
        Console.WriteLine("3. Temperature Converter");
        Console.WriteLine("4. Advanced Text Analyzer");
        Console.WriteLine("5. Number Analyzer");
        Console.WriteLine("6. Guess the Number Game");
        Console.WriteLine("7. Shopping Cart");

        Console.WriteLine("Enter your choice (1-7): ");
        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Program1 p1 = new Program1();
                p1.Run();
                break;
            case "12":
                Program12 p12 = new Program12(); 
                p12.Run();
                break;
            case "2":
                Program2 p2 = new Program2();
                p2.Run();
                break;
            case "3":
                Program3 p3 = new Program3();
                p3.Run();
                break;
            case "4":
                Program4 p4 = new Program4();
                p4.Run();
                break;
            case "5":
                Program5 p5 = new Program5();
                p5.Run();
                break;
            case "6":
                Program6 p6 = new Program6();
                p6.Run();
                break;
            case "7":
                Program7 p7 = new Program7();
                p7.Run();
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
