using System;
using Task1;

public class Program
{
    public static void Main(string[] args)
    {
        // Creating first object
        Student s1 = new Student();
        s1.name = "Samba";
        s1.age = 20;
        s1.address = "Itahari";

        // Creating second object
        Student s2 = new Student();
        s2.name = "Sambaa2";
        s2.age = 21;
        s2.address = "Biratnagar";

        // Displaying details of first student
        Console.WriteLine("----- Student 1 -----");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        // Displaying details of second student
        Console.WriteLine("\n----- Student 2 -----");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Displaying static field
        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);
    }
}