using System;
using System.IO;

namespace Homework
{
    internal class NumberFileAnalyzer
    {
        public static void GenerateNumbersFile(string filePath, int count)
        {
            Random rnd = new Random();
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = rnd.Next(-99999, 100000).ToString();
            }

            File.WriteAllLines(filePath, lines);
            Console.WriteLine($"Generated {count} numbers in {filePath}");
        }

        public static void AnalyzeAndSplit(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: Numbers file does not exist.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            int total = lines.Length;

            int[] positive = new int[total];
            int[] negative = new int[total];
            int[] twoDigit = new int[total];
            int[] fiveDigit = new int[total];

            int posCount = 0;
            int negCount = 0;
            int twoDigitCount = 0;
            int fiveDigitCount = 0;

            for (int i = 0; i < total; i++)
            {
                if (!int.TryParse(lines[i].Trim(), out int num))
                {
                    continue;
                }

                if (num > 0)
                {
                    positive[posCount] = num;
                    posCount++;
                }
                else if (num < 0)
                {
                    negative[negCount] = num;
                    negCount++;
                }

                int absVal = Math.Abs(num);
                if (absVal >= 10 && absVal <= 99)
                {
                    twoDigit[twoDigitCount] = num;
                    twoDigitCount++;
                }
                else if (absVal >= 10000 && absVal <= 99999)
                {
                    fiveDigit[fiveDigitCount] = num;
                    fiveDigitCount++;
                }
            }

            WriteNumbers("positive_numbers.txt", positive, posCount);
            WriteNumbers("negative_numbers.txt", negative, negCount);
            WriteNumbers("two_digit_numbers.txt", twoDigit, twoDigitCount);
            WriteNumbers("five_digit_numbers.txt", fiveDigit, fiveDigitCount);

            Console.WriteLine($"Positive numbers: {posCount} (saved to positive_numbers.txt)");
            Console.WriteLine($"Negative numbers: {negCount} (saved to negative_numbers.txt)");
            Console.WriteLine($"Two-digit numbers: {twoDigitCount} (saved to two_digit_numbers.txt)");
            Console.WriteLine($"Five-digit numbers: {fiveDigitCount} (saved to five_digit_numbers.txt)");
        }

        private static void WriteNumbers(string path, int[] source, int count)
        {
            string[] lines = new string[count];
            for (int i = 0; i < count; i++)
            {
                lines[i] = source[i].ToString();
            }
            File.WriteAllLines(path, lines);
        }
    }
}