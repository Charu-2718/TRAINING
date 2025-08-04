//For conditional statements and loopings 

// Exercise1: NUmber Analyser
class Program5
{
    public void Run()
    {
        Console.Write("Enter the number you want (or type 'exit' to quit): ");
        string numberInput = Console.ReadLine();
        if (IsExit(numberInput)) return;

        bool isNumberValid = int.TryParse(numberInput, out int num);
        if (!isNumberValid)
        {
            Console.WriteLine("Invalid number input.");
            return;
        }

        Console.WriteLine("\nEnter the number from the list for that operation:");
        Console.WriteLine("1. Positive, Negative, or Zero");
        Console.WriteLine("2. Even or Odd");
        Console.WriteLine("3. Prime or Not Prime");
        Console.Write("Your choice (1-3) or type 'exit': ");
        string choiceInput = Console.ReadLine();
        if (IsExit(choiceInput)) return;

        bool isChoiceValid = int.TryParse(choiceInput, out int choice);
        if (!isChoiceValid)
        {
            Console.WriteLine("Invalid choice input.");
            return;
        }

        switch (choice)
        {
            case 1:
                if (num > 0)
                    Console.WriteLine("Positive Number.");
                else if (num < 0)
                    Console.WriteLine("Negative Number.");
                else
                    Console.WriteLine("The number is zero.");
                break;

            case 2:
                if (num % 2 == 0)
                    Console.WriteLine("The number is even.");
                else
                    Console.WriteLine("The number is odd.");
                break;

            case 3:
                if (IsPrime(num))
                    Console.WriteLine("The number is prime.");
                else
                    Console.WriteLine("Not a prime number.");
                break;

            default:
                Console.WriteLine("Invalid choice! Please choose 1, 2, or 3.");
                break;
        }
    }

    private bool IsPrime(int a)
    {
        if (a <= 1) return false;
        for (int i = 2; i <= Math.Sqrt(a); i++)
        {
            if (a % i == 0)
                return false;
        }
        return true;
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}
