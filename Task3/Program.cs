class Program
{
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
            {
                Console.WriteLine(n);
            }
        }
    }

    static void Main(string[] args)
    {
        int[] nums = { 3, 4, 5, 6, 18, 7, 21, 19, 24, 32, 40};

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("Numbers greater than 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}
