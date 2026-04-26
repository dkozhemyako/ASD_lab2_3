using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter number of questions (n): ");
        int n = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Enter number of questions in one ticket (k): ");
        int k = int.Parse(Console.ReadLine() ?? "0");

        if (n <= 0 || k <= 0)
        {
            Console.WriteLine("n and k must be positive.");
            return;
        }

        if (k > n)
        {
            Console.WriteLine("k cannot be greater than n.");
            return;
        }

        long result = Combination(n, k);

        Console.WriteLine("Type: combination without repetitions");
        Console.WriteLine("Number of tickets: " + result);
    }

    static long Combination(int n, int k)
    {
        // симетрія: C(n,k) = C(n, n-k)
        if (k > n - k) k = n - k;

        long value = 1;

        for (int i = 1; i <= k; i++)
        {
            value = value * (n - k + i) / i;
        }

        return value;
    }
}