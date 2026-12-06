using System;
using System.IO;

namespace Homework
{
    internal class FileWordReplacer
    {
        public static void ReplaceWord(string filePath, string targetWord, string replacementWord)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                Console.WriteLine("Error: File does not exist.");
                return;
            }

            if (string.IsNullOrEmpty(targetWord))
            {
                Console.WriteLine("Error: Target word cannot be empty.");
                return;
            }

            string content = File.ReadAllText(filePath);
            int replacements = 0;
            int index = 0;

            while (index <= content.Length - targetWord.Length)
            {
                int found = content.IndexOf(targetWord, index, StringComparison.Ordinal);
                if (found == -1)
                {
                    break;
                }
                replacements++;
                index = found + targetWord.Length;
            }

            string updated = content.Replace(targetWord, replacementWord);
            File.WriteAllText(filePath, updated);

            Console.WriteLine($"Replaced '{targetWord}' with '{replacementWord}'. Total replacements: {replacements}");
        }
    }
}