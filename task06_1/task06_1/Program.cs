using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите текст на русском:");
        string text = Console.ReadLine();
        string result = Transliterate(text);
        Console.WriteLine("Текст в транслитерации:");
        Console.WriteLine(result);
    }

    static string Transliterate(string text)
    {
        Dictionary<char, string> translitTable = new Dictionary<char, string>()
        {
            {'А', "A"}, {'а', "a"},
            {'Б', "B"}, {'б', "b"},
            {'В', "V"}, {'в', "v"},
            {'Г', "G"}, {'г', "g"},
            {'Д', "D"}, {'д', "d"},
            {'Е', "E"}, {'е', "e"},
            {'Ё', "E"}, {'ё', "e"},
            {'Ж', "ZH"}, {'ж', "zh"},
            {'З', "Z"}, {'з', "z"},
            {'И', "I"}, {'и', "i"},
            {'Й', "I"}, {'й', "i"},
            {'К', "K"}, {'к', "k"},
            {'Л', "L"}, {'л', "l"},
            {'М', "M"}, {'м', "m"},
            {'Н', "N"}, {'н', "n"},
            {'О', "O"}, {'о', "o"},
            {'П', "P"}, {'п', "p"},
            {'Р', "R"}, {'р', "r"},
            {'С', "S"}, {'с', "s"},
            {'Т', "T"}, {'т', "t"},
            {'У', "U"}, {'у', "u"},
            {'Ф', "F"}, {'ф', "f"},
            {'Х', "KH"}, {'х', "kh"},
            {'Ц', "TS"}, {'ц', "ts"},
            {'Ч', "CH"}, {'ч', "ch"},
            {'Ш', "SH"}, {'ш', "sh"},
            {'Щ', "SHCH"}, {'щ', "shch"},
            {'Ъ', "IE"}, {'ъ', "ie"},
            {'Ы', "Y"}, {'ы', "y"},
            {'Ь', ""}, {'ь', ""},
            {'Э', "E"}, {'э', "e"},
            {'Ю', "IU"}, {'ю', "iu"},
            {'Я', "IA"}, {'я', "ia"}
        };

        string result = "";
        foreach (char c in text)
        {
            if (translitTable.ContainsKey(c))
            {
                result += translitTable[c];
            }
            else
            {
                result += c;
            }
        }
        return result;
    }
}