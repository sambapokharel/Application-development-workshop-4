namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String num = Console.ReadLine();
            
            bool success= int.TryParse(num, out int mark);
            String num2 = Console.ReadLine();
           
            bool succ = int.TryParse(num2, out int total);
            double percentage = mark / total * 100;
            Console.WriteLine($"The Percentage is {percentage}");

        }
    }
}
