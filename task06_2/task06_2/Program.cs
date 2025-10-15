using System;

class Program
{
    static void Main()
    {
        string word = "апельсин";

        string word1 = GetFirstWord(word);
        string word2 = GetSecondWord(word);

        Console.WriteLine($"Дано слово: {word}");
        Console.WriteLine($"Полученные слова: {word1} и {word2}");
    }

    static string GetFirstWord(string word)
    {


        string part1 = word.Substring(2, 1);
        string part2 = word.Substring(4, 1);
        string part3 = word.Substring(6, 1);
        string part4 = word.Substring(7, 1);

        return part1 + part2 + part3 + part4;
    }

    static string GetSecondWord(string word)
    {


        string part1 = word.Substring(8, 1);
        string part2 = word.Substring(2, 1);
        string part3 = word.Substring(0, 1);
        string part4 = word.Substring(6, 1);
        string part5 = word.Substring(6, 1);
        string part6 = word.Substring(4, 1);
        string part7 = word.Substring(5, 1);
        string part8 = word.Substring(7, 1);

        return part1 + part2 + part3 + part4 + part5 + part6 + part7 + part8;
    }
}