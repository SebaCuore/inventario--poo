using System.Globalization;

namespace Inventory.ConsoleApp;

static class ConsoleInput
{
    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = ReadLine();

            if (text != "")
            {
                return text;
            }

            Console.WriteLine("The value cannot be empty.");
        }
    }

    public static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (decimal.TryParse(ReadLine(), out decimal value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a number greater than 0.");
        }
    }

    public static int ReadInteger(string prompt, int min)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(ReadLine(), out int value) && value >= min)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number greater than or equal to {min}.");
        }
    }

    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (DateOnly.TryParseExact(ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            {
                return date;
            }

            Console.WriteLine("Enter a date in the format dd/mm/yyyy, for example 15/12/2026.");
        }
    }

    public static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string answer = ReadLine().ToLowerInvariant();

            if (answer == "y")
            {
                return true;
            }

            if (answer == "n")
            {
                return false;
            }

            Console.WriteLine("Answer y or n.");
        }
    }

    public static string ReadLine()
    {
        return (Console.ReadLine() ?? "").Trim();
    }
}
