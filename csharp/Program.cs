using System;
using System.Globalization;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        try
        {
            while (true)
            {
                Console.WriteLine("\n1. Calculator\n2. Temperature converter\n3. Student average\n0. Exit");
                switch (ReadInput("Choose a task: "))
                {
                    case "1":
                        Calculator();
                        break;
                    case "2":
                        ConvertTemperature();
                        break;
                    case "3":
                        StudentAverage();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Choose a number from 0 to 3.");
                        break;
                }
            }
        }
        catch (EndOfStreamException)
        {
            // Console input has ended.
        }
    }

    static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        if (input == null)
            throw new EndOfStreamException();
        return input.Trim();
    }

    static double ReadNumber(string prompt)
    {
        while (true)
        {
            double number;
            if (double.TryParse(ReadInput(prompt), NumberStyles.Float,
                CultureInfo.InvariantCulture, out number)
                && !double.IsNaN(number) && !double.IsInfinity(number))
                return number;

            Console.WriteLine("Enter a valid number.");
        }
    }

    static string FormatNumber(double number)
    {
        return number.ToString("g12", CultureInfo.InvariantCulture);
    }

    static void Calculator()
    {
        double first = ReadNumber("First number: ");
        double second = ReadNumber("Second number: ");
        double result;

        switch (ReadInput("Operation (+, -, *, /): "))
        {
            case "+":
                result = first + second;
                break;
            case "-":
                result = first - second;
                break;
            case "*":
                result = first * second;
                break;
            case "/":
                if (second == 0)
                {
                    Console.WriteLine("Cannot divide by zero.");
                    return;
                }
                result = first / second;
                break;
            default:
                Console.WriteLine("Invalid operation.");
                return;
        }

        Console.WriteLine("Result: " + FormatNumber(result));
    }

    static void ConvertTemperature()
    {
        string direction = ReadInput("Direction (C or F): ").ToUpperInvariant();
        if (direction == "C")
        {
            double celsius = ReadNumber("Temperature in Celsius: ");
            double fahrenheit = celsius * 1.8 + 32;
            Console.WriteLine("{0}°C = {1}°F", FormatNumber(celsius), FormatNumber(fahrenheit));
        }
        else if (direction == "F")
        {
            double fahrenheit = ReadNumber("Temperature in Fahrenheit: ");
            double celsius = (fahrenheit - 32) / 1.8;
            Console.WriteLine("{0}°F = {1}°C", FormatNumber(fahrenheit), FormatNumber(celsius));
        }
        else
        {
            Console.WriteLine("Enter C or F.");
        }
    }

    static void StudentAverage()
    {
        int count;
        while (!int.TryParse(ReadInput("How many grades? "), out count) || count <= 0)
            Console.WriteLine("Enter a positive whole number.");

        double total = 0;
        for (int index = 0; index < count; index++)
        {
            double grade = ReadNumber("Grade " + (index + 1) + ": ");
            while (grade < 1 || grade > 6)
            {
                Console.WriteLine("Enter a grade from 1 to 6.");
                grade = ReadNumber("Grade " + (index + 1) + ": ");
            }
            total += grade;
        }

        double average = total / count;
        Console.WriteLine("Average: " + average.ToString("F2", CultureInfo.InvariantCulture));
        if (average >= 3)
            Console.WriteLine("The student passed.");
        else
            Console.WriteLine("The student did not pass.");
    }
}
