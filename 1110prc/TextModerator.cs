using System;
using System.IO;

namespace Homework
{
    internal class TextModerator
    {
        public static void ModerateFile(string textFilePath, string bannedWordsFilePath)
        {
            if (string.IsNullOrWhiteSpace(textFilePath) || !File.Exists(textFilePath))
            {
                Console.WriteLine("Error: Text file does not exist.");
                return;
            }

            if (string.IsNullOrWhiteSpace(bannedWordsFilePath) || !File.Exists(bannedWordsFilePath))
            {
                Console.WriteLine("Error: Banned words file does not exist.");
                return;
            }

            string text = File.ReadAllText(textFilePath);
            string bannedRaw = File.ReadAllText(bannedWordsFilePath);
            string[] bannedWords = bannedRaw.Split(new char[] { ' ', '\r', '\n', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);

            int totalMasked = 0;

            for (int i = 0; i < bannedWords.Length; i++)
            {
                string word = bannedWords[i];
                string stars = new string('*', word.Length);

                while (true)
                {
                    int idx = text.IndexOf(word, StringComparison.Ordinal);
                    if (idx == -1)
                    {
                        break;
                    }
                    text = text.Remove(idx, word.Length).Insert(idx, stars);
                    totalMasked++;
                }
            }

            File.WriteAllText(textFilePath, text);
            Console.WriteLine($"Moderation finished. Masked words count: {totalMasked}");
            Console.WriteLine("--- Moderated text ---");
            Console.WriteLine(text);
        }
    }
}