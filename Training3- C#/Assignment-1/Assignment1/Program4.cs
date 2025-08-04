//Exercise 4: Advanced Text Analyzer
class Program4
{
    public void Run()
    {
        Console.WriteLine("Enter the paragraph (or type 'exit' to quit):");
        string para = Console.ReadLine();

        if (IsExit(para)) return;

        // Ask if punctuation should be removed
        Console.Write("Do you want to remove punctuation? (1 for Yes / 0 for No): ");
        string optionInput = Console.ReadLine();

        if (IsExit(optionInput)) return;

        bool removePunctuation = false;
        if (int.TryParse(optionInput, out int choice))
        {
            removePunctuation = (choice == 1);
        }
        else
        {
            Console.WriteLine("Invalid input. Assuming punctuation should not be removed.");
        }

        if (removePunctuation)
        {
            para = para.Replace(".", "")
                       .Replace(",", "")
                       .Replace("!", "")
                       .Replace("?", "")
                       .Replace(";", "")
                       .Replace(":", "");
        }

        string[] words = para.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int totalWords = words.Length;

        if (totalWords == 0)
        {
            Console.WriteLine("No words found in the paragraph.");
            return;
        }

        Console.WriteLine($"\nThe count of words is: {totalWords}");

        int totalCharacters = 0;
        foreach (string word in words)
        {
            totalCharacters += word.Length;
        }

        double averageWordLength = (double)totalCharacters / totalWords;
        Console.WriteLine($"The average word length is: {Math.Round(averageWordLength, 2)}");
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}