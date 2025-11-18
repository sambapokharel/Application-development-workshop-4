using System;
namespace Task4;

public class Program
{
    public static void Main(string[] args)
    {
        // Object created using default constructor
        Player p1 = new Player();

        // Printing values of p1 (will be default values)
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name: " + p1.playerName);
        Console.WriteLine("Level: " + p1.level);
        Console.WriteLine("Health: " + p1.health);

        Console.WriteLine();

        // Object created using parameterized constructor
        Player p2 = new Player("SAMBA POKHAREL", 10, 100);

        // Printing values of p2
        Console.WriteLine("Player 2 Details:");
        Console.WriteLine("Name: " + p2.playerName);
        Console.WriteLine("Level: " + p2.level);
        Console.WriteLine("Health: " + p2.health);
    }
}