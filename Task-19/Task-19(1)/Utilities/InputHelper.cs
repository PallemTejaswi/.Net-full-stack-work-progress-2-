
using System;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        // Read String
        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        // Read Integer
        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    int value = int.Parse(Console.ReadLine() ?? "");

                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid integer.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large. Please try again.");
                }
            }
        }

        // Read Double
        public static double ReadDouble(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    double value = double.Parse(Console.ReadLine() ?? "");

                    if (double.IsNaN(value) || double.IsInfinity(value))
                    {
                        Console.WriteLine("Please enter a valid finite number.");
                        continue;
                    }

                    return value;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large. Please try again.");
                }
            }
        }

        // Read Decimal
        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);
                    return decimal.Parse(Console.ReadLine() ?? "");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid amount.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Amount is too large. Please try again.");
                }
            }
        }
    }
}
