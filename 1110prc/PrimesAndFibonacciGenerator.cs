using System;
using System.IO;

namespace Homework
{
    internal class PrimesAndFibonacciGenerator
    {
        public static void GenerateAndSave(string primesPath, string fibPath, int totalCount)
        {
            Random rnd = new Random();
            int[] primes = new int[totalCount];
            int[] fibs = new int[totalCount];
            int primeCount = 0;
            int fibCount = 0;

            for (int i = 0; i < totalCount; i++)
            {
                int num = rnd.Next(0, 1000);

                if (IsPrime(num))
                {
                    primes[primeCount] = num;
                    primeCount++;
                }

                if (IsFibonacci(num))
                {
                    fibs[fibCount] = num;
                    fibCount++;
                }
            }

            WriteToFile(primesPath, primes, primeCount);
            WriteToFile(fibPath, fibs, fibCount);

            Console.WriteLine($"Generated numbers: {totalCount}");
            Console.WriteLine($"Primes saved to {primesPath}: {primeCount}");
            Console.WriteLine($"Fibonacci numbers saved to {fibPath}: {fibCount}");
        }

        private static void WriteToFile(string path, int[] arr, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = arr[i].ToString();
            }
            File.WriteAllLines(path, lines);
        }

        private static bool IsPrime(int num)
        {
            if (num < 2)
            {
                return false;
            }
            for (int i = 2; i < num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsFibonacci(int num)
        {
            if (num < 0)
            {
                return false;
            }
            if (num == 0 || num == 1)
            {
                return true;
            }

            int a = 0;
            int b = 1;
            while (b < num)
            {
                int next = a + b;
                a = b;
                b = next;
            }

            return b == num;
        }
    }
}