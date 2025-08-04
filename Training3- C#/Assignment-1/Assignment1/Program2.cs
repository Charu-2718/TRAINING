using System;

class Program2
{
    public void Run()
    {
        Console.WriteLine("Enter the text you want to work with (or type 'exit' to quit): ");
        string text = Console.ReadLine();
        if (IsExit(text)) return;

        string result = text.Trim();
        Console.WriteLine($"\nTrimmed (no spaces at start/end): {result}");

        string trailing = text.TrimEnd();
        Console.WriteLine($"Trailing spaces removed: {trailing}");

        string leading = text.TrimStart();
        Console.WriteLine($"Leading spaces removed: {leading}");

        Console.WriteLine("\nEnter your choice:");
        Console.WriteLine("u. For Upper case");
        Console.WriteLine("l. For Lower case");
        string choiceInput = Console.ReadLine();
        if (IsExit(choiceInput)) return;

        if (string.IsNullOrWhiteSpace(choiceInput))
        {
            Console.WriteLine("No choice provided.");
            return;
        }

        char choice = char.ToLower(choiceInput[0]);

        string upperText = text.ToUpper().Trim();
        string lowerText = text.ToLower().Trim();

        switch (choice)
        {
            case 'u':
                Console.WriteLine($"Upper case text: {upperText}");
                break;
            case 'l':
                Console.WriteLine($"Lower case text: {lowerText}");
                break;
            default:
                Console.WriteLine("Invalid choice.");
                break;
        }

        // Substring section
        Console.WriteLine("\nEnter start index for substring (0-based): ");
        string startInput = Console.ReadLine();
        if (IsExit(startInput)) return;

        Console.WriteLine("Enter end index for substring: ");
        string endInput = Console.ReadLine();
        if (IsExit(endInput)) return;

        bool isStartValid = int.TryParse(startInput, out int startIndex);
        bool isEndValid = int.TryParse(endInput, out int endIndex);

        if (!isStartValid || !isEndValid)
        {
            Console.WriteLine("Invalid input: Please enter valid integer indices.");
            return;
        }

        if (startIndex >= 0 && endIndex < result.Length && startIndex <= endIndex)
        {
            string substring = result.Substring(startIndex, endIndex - startIndex + 1);
            Console.WriteLine($"Extracted substring: {substring}");
        }
        else
        {
            Console.WriteLine("Invalid range: Please check the indices.");
        }

        // replace functionality
        Console.WriteLine("\nDo you want to replace any text? (yes/no): ");
        string replaceChoice = Console.ReadLine();
        if (IsExit(replaceChoice)) return;

        if (replaceChoice.Trim().ToLower() == "yes")
        {
            Console.WriteLine("Enter the text you want to replace:");
            string oldText = Console.ReadLine();
            if (IsExit(oldText)) return;

            Console.WriteLine("Enter the new text:");
            string newText = Console.ReadLine();
            if (IsExit(newText)) return;

            string replaced = result.Replace(oldText, newText);
            Console.WriteLine($"Updated text after replacement: {replaced}");
        }
        else
        {
            Console.WriteLine("No replacement performed.");
        }
    }

    private bool IsExit(string input)
    {
        return input?.Trim().ToLower() == "exit";
    }
}
