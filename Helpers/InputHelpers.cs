namespace MortgageCalculator.Helpers;
public static class InputHelpers
{
    public static bool GetInputAsBoolean(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (input!.StartsWith("y", StringComparison.OrdinalIgnoreCase)) return true;

            if (input!.StartsWith("n", StringComparison.OrdinalIgnoreCase)) return false;

            Console.WriteLine("\t!!!Invalid Input. Please try again (Y/N).");

        }
    }

    public static int GetInputAsInt(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!int.TryParse(input, out int intVal))
            {
                Console.WriteLine("\t!!!Invalid Input. Please enter an integer");
                continue;
            }

            bool confirm = GetInputAsBoolean($"You entered {intVal}. Is this correct? (Y/N)");

            if (confirm) return intVal;
        }
    }

    public static decimal GetInputAsDecimal(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(input, out decimal decimalVal))
            {
                Console.WriteLine("\t!!!Invalid Input. Please enter a valid decimal number");
                continue;
            }

            bool confirm = GetInputAsBoolean($"You entered {decimalVal:N2}. Is this correct? (Y/N)");

            if (confirm) return decimalVal;
        }
    }

    public static string GetInputAsString(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("\t!!!Input cannot be empty. Please enter a string");
                continue;
            }
            bool confirm = GetInputAsBoolean($"You entered {input}. Is this correct? (Y/N)?");

            if (confirm) return input;
        }
    }

    public static int GetLoanTerm(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!int.TryParse(input, out int intVal))
            {
                Console.WriteLine("\t!!!Invalid Input. Please enter 15 or 30");
                continue;
            }

            if (intVal == 15 || intVal == 30)
            {
                if (GetInputAsBoolean($"You entered {intVal} years. Is this correct? (Y/N)"))
                    return intVal;
            }
            else
            {
                Console.WriteLine("\t!!!Invalid Input. Loan term must be 15 or 30 years");
            }
        }
    } 
}


