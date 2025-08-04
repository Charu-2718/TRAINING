

//Exercise 3: Temperature Converter from fahrenheit to celsius
class Program3
{
    public void Run()
    {
        Console.WriteLine("Welcome to the Temperature Converter!");

        Console.Write("Enter temperature in Fahrenheit (or type 'exit' to quit): ");
        string input = Console.ReadLine();

        if (IsExit(input)) return;

        bool isValid = double.TryParse(input, out double tempFahrenheit);

        if (!isValid)
        {
            Console.WriteLine("Invalid input. Please enter a valid numeric temperature.");
            return;
        }

        double celsius = (tempFahrenheit - 32) * 5 / 9;
        Console.WriteLine($"The converted temperature in Celsius is: {Math.Round(celsius, 2)} °C");
    }

    private bool IsExit(string input)
    {
        return input.Trim().ToLower() == "exit";
    }
}