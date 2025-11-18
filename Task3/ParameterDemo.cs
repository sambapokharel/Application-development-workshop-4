public class ParameterDemo
{
    // 1. Increase method using ref
    public void Increase(ref int number)
    {
        number = number + 10;
    }

    // 2. GetFullName method using out
    public void GetFullName(out string fullname)
    {
        fullname = "Samba Pokharel";  // Assign your full name here
    }

    // 3. SumAll method using params
    public int SumAll(params int[] numbers)
    {
        int sum = 0;
        foreach (int num in numbers)
        {
            sum += num;
        }
        return sum;
    }
}