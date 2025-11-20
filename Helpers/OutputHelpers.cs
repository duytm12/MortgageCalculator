namespace MortgageCalculator.Helpers;
public static class OutputHelpers
{
    public static void PrintStars(char c, int num)
    {
        Console.WriteLine(new string(c, num));
    }

    public static void ShowMenu()
    {
        PrintStars('=', 80);
        Console.WriteLine($"{"| Welcome to The Mortgage Calculator", -79}|");
        PrintStars('-', 80);
        Console.WriteLine($"{"| Welcome to The Mortgage Calculator", -79}|");

        PrintStars('=', 80);

    }
}

