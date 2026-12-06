using System;

namespace Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Task 1
            Console.WriteLine("=== Task 1 ===");
            PrimesAndFibonacciGenerator.GenerateAndSave("primes.txt", "fibonacci.txt", 100);

            Console.WriteLine("==========");

            // Task 2
            Console.WriteLine("=== Task 2 ===");
            Console.Write("Enter file path: ");
            string replacePath = Console.ReadLine();
            Console.Write("Enter word to find: ");
            string oldWord = Console.ReadLine();
            Console.Write("Enter replacement word: ");
            string newWord = Console.ReadLine();
            FileWordReplacer.ReplaceWord(replacePath, oldWord, newWord);

            Console.WriteLine("==========");

            // Task 3
            Console.WriteLine("=== Task 3 ===");
            Console.Write("Enter text file path: ");
            string textPath = Console.ReadLine();
            Console.Write("Enter banned words file path: ");
            string bannedPath = Console.ReadLine();
            TextModerator.ModerateFile(textPath, bannedPath);

            Console.WriteLine("==========");

            // Task 4
            Console.WriteLine("=== Task 4 ===");
            Console.Write("Enter file path to reverse: ");
            string reversePath = Console.ReadLine();
            FileReverser.ReverseToNewFile(reversePath);

            Console.WriteLine("==========");

            // Task 5
            Console.WriteLine("=== Task 5 ===");
            string numbersFile = "numbers_100k.txt";
            NumberFileAnalyzer.GenerateNumbersFile(numbersFile, 100000);
            NumberFileAnalyzer.AnalyzeAndSplit(numbersFile);
        }
    }
}