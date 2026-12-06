using System;
using System.IO;

namespace Homework
{
    internal class FileReverser
    {
        public static void ReverseToNewFile(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
            {
                Console.WriteLine("Error: Source file does not exist.");
                return;
            }

            string content = File.ReadAllText(sourcePath);
            char[] chars = content.ToCharArray();
            System.Array.Reverse(chars);
            string reversedContent = new string(chars);

            string dir = Path.GetDirectoryName(sourcePath);
            string nameWithoutExt = Path.GetFileNameWithoutExtension(sourcePath);
            string ext = Path.GetExtension(sourcePath);
            string outputPath = Path.Combine(dir, nameWithoutExt + "_reversed" + ext);

            File.WriteAllText(outputPath, reversedContent);
            Console.WriteLine($"Reversed file created: {outputPath}");
        }
    }
}