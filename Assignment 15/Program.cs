
using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        // 1. Race Condition
        int balance1 = 10000;

        Parallel.For(0, 10000, i =>
        {
            balance1--;
        });

        Console.WriteLine("===== RACE CONDITION =====");
        Console.WriteLine("Expected Balance: 0");
        Console.WriteLine("Actual Balance: " + balance1);


        // 2. Using Lock
        int balance2 = 10000;
        object balanceLock = new object();

        Parallel.For(0, 10000, i =>
        {
            lock (balanceLock)
            {
                balance2--;
            }
        });

        Console.WriteLine("\n===== USING LOCK =====");
        Console.WriteLine("Expected Balance: 0");
        Console.WriteLine("Actual Balance: " + balance2);


        // 3. Using Interlocked
        int balance3 = 10000;

        Parallel.For(0, 10000, i =>
        {
            Interlocked.Decrement(ref balance3);
        });

        Console.WriteLine("\n===== USING INTERLOCKED =====");
        Console.WriteLine("Expected Balance: 0");
        Console.WriteLine("Actual Balance: " + balance3);



    }
}
