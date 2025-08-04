
//Exercise 2: Guess the Number Game

class Program6
{
    public void Run()
    {
        Console.WriteLine("🎯 Welcome to Guess the Number Game!");
        Console.Write("Enter number of attempts (or type 'exit' to quit): ");
        string attemptInput = Console.ReadLine();
        if (IsExit(attemptInput)) return;

        bool isValidAttempt = int.TryParse(attemptInput, out int attempts);
        if (!isValidAttempt || attempts <= 0)
        {
            Console.WriteLine("Invalid input. Attempts must be a positive number.");
            return;
        }

        Random random = new Random();
        int compChoice = random.Next(1, 101); // 1 to 100

        bool guessedCorrectly = false;

        while (attempts > 0)
        {
            Console.Write($"\nEnter your guess (1-100) [Attempts left: {attempts}]: ");
            string guessInput = Console.ReadLine();
            if (IsExit(guessInput)) return;

            bool isValidGuess = int.TryParse(guessInput, out int userGuess);
            if (!isValidGuess || userGuess < 1 || userGuess > 100)
            {
                Console.WriteLine("Invalid guess. Please enter a number between 1 and 100.");
                continue;
            }

            if (userGuess < compChoice)
            {
                Console.WriteLine("Too low! Try again.");
            }
            else if (userGuess > compChoice)
            {
                Console.WriteLine("Too high! Try again.");
            }
            else
            {
                Console.WriteLine("🎉 Hurray!! You guessed it right.");
                guessedCorrectly = true;
                break;
            }

            attempts--;
        }

        if (!guessedCorrectly)
        {
            Console.WriteLine($"You've run out of attempts. The correct number was {compChoice}.");
        }
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}