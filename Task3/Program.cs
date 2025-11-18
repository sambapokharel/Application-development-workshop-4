using System;
namespace Task3;

public class Program
{
    public static void Main(string[] args)
    {
        // Create object of ParameterDemo
        ParameterDemo pd = new ParameterDemo();

        // 1. Calling Increase(ref)
        int value = 5;
        pd.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        // 2. Calling GetFullName(out)
        string myName;
        pd.GetFullName(out myName);
        Console.WriteLine("Full Name: " + myName);

        // 3. Calling SumAll(params)
        int total = pd.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}