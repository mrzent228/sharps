using System;
using System.IO;
using System.Text;

class Program
{
    public delegate string TextOperation(string text);

    static void Main()
    {
        string inputFile = "textPD22.txt";
        string outputFile = "resultPD22.txt";

        if (!File.Exists(inputFile))
        {
            string content = "C# is the backbone of modern development, from enterprise apps to indie games.\n" +
                             "With its elegant syntax and powerful .NET ecosystem, it turns complex ideas into reality.\n" +
                             "It’s where performance meets developer productivity.\n" +
                             "PD22";
            File.WriteAllText(inputFile, content, Encoding.UTF8);
        }

        File.WriteAllText(outputFile, string.Empty);

        ProcessFile(inputFile, outputFile, ToUpperCase);
        ProcessFile(inputFile, outputFile, CountChars);
        ProcessFile(inputFile, outputFile, CountWords);

        Console.WriteLine("Глянь файл resultPD22.txt");
    }

    static string ToUpperCase(string text) => "UPPERCASE:\n" + text.ToUpper();

    static string CountChars(string text) => "Кількість символів у файлі: " + text.Length;

    static string CountWords(string text)
    {
        var words = text.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        return "Кількість слів у файлі: " + words.Length;
    }

    static void ProcessFile(string inputPath, string outputPath, TextOperation operation)
    {
        try
        {
            string text = File.ReadAllText(inputPath);
            string result = operation(text);

            File.AppendAllText(outputPath, result + "\n" + new string(' ', 20) + "\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }
}