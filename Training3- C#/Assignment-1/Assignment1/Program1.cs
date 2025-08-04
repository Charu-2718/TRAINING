using System;

class Program1
{
    public void Run()
    {
        Console.WriteLine("Enter the first name (or type 'exit' to quit): ");
        string firstName = Console.ReadLine();
        if (IsExit(firstName)) return;

        Console.WriteLine("Enter the last name (or type 'exit' to quit): ");
        string lastName = Console.ReadLine();
        if (IsExit(lastName)) return;

        Console.WriteLine("Enter the age (or type 'exit' to quit): ");
        string ageInput = Console.ReadLine();
        if (IsExit(ageInput)) return;

        bool isAgeValid = int.TryParse(ageInput, out int age);
        if (!isAgeValid)
        {
            Console.WriteLine("Invalid age input.");
            return;
        }

        Console.WriteLine("Enter the favourite color (or type 'exit' to quit): ");
        string favColor = Console.ReadLine();
        if (IsExit(favColor)) return;

        Console.WriteLine($"My name is: {firstName} {lastName} and my age is: {age}. My favourite color is {favColor}");
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}

class Program12
{
    public void Run()
    {
        Console.WriteLine("Enter your full name (or type 'exit' to quit): ");
        string fullName = Console.ReadLine();
        if (IsExit(fullName)) return;

        Console.WriteLine("Enter your gender (M/F/Other) (or type 'exit' to quit): ");
        string genderInput = Console.ReadLine();
        if (IsExit(genderInput)) return;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("Full name cannot be empty.");
            return;
        }

        char gender = char.ToUpper(genderInput[0]);
        string[] nameParts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string firstName = nameParts[0];
        string lastName = nameParts.Length > 1 ? nameParts[1] : "";

        switch (gender)
        {
            case 'F':
                Console.WriteLine($"Miss your first name is {firstName} and last name is {lastName}");
                break;
            case 'M':
                Console.WriteLine($"Mister your first name is {firstName} and last name is {lastName}");
                break;
            default:
                Console.WriteLine($"Your first name is {firstName} and last name is {lastName}");
                break;
        }
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}
