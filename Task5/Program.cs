using System;
namespace Task5;

public class Program
{
    public static void Main(string[] args)
    {
        // =======================
        // Part 1: Enum + Day Check
        // =======================

        Console.Write("Enter a day: ");
        string inputDay = Console.ReadLine().Trim().ToLower();

        DayType type;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }

        Console.WriteLine("It is: " + type);
        Console.WriteLine();

        // =======================
        // Part 2: Record Example
        // =======================

        // Create first book object
        Book b1 = new Book("C# Fundamentals", "Samba Pokahrel", 599.99);

        // Create second object using with expression
        Book b2 = b1 with { title = "Advanced C#", price = 899.99 };

        // Print first object
        Console.WriteLine("Book 1 Details:");
        Console.WriteLine(b1);

        Console.WriteLine();

        // Deconstruct second object into variables
        var (title, author, price) = b2;

        Console.WriteLine("Book 2 Details (Deconstructed):");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
    }
}