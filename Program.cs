using System;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        Console.WriteLine("Введите текст на английском языке:");
        string input = Console.ReadLine();

        string leetText = ConvertToLeet(input);
        Console.WriteLine($"Leet версия: {leetText}");
    }

    static string ConvertToLeet(string text)
    {
        var leetDict = new Dictionary<char, string>()
        {
            {'a', "4"}, {'A', "4"},
            {'b', "8"}, {'B', "8"},
            {'c', "("}, {'C', "("},
            {'d', "[)"}, {'D', "[)"},
            {'e', "3"}, {'E', "3"},
            {'f', "|="}, {'F', "|="},
            {'g', "6"}, {'G', "6"},
            {'h', "#"}, {'H', "#"},
            {'i', "1"}, {'I', "1"},
            {'j', "_|"}, {'J', "_|"},
            {'k', "|<"}, {'K', "|<"},
            {'l', "|"}, {'L', "|"},
            {'m', "|\\/|"}, {'M', "|\\/|"},
            {'n', "|\\|"}, {'N', "|\\|"},
            {'o', "0"}, {'O', "0"},
            {'p', "|>"}, {'P', "|>"},
            {'q', "0,"}, {'Q', "0,"},
            {'r', "|2"}, {'R', "|2"},
            {'s', "5"}, {'S', "5"},
            {'t', "7"}, {'T', "7"},
            {'u', "|_|"}, {'U', "|_|"},
            {'v', "\\/"}, {'V', "\\/"},
            {'w', "\\/\\/"}, {'W', "\\/\\/"},
            {'x', "><"}, {'X', "><"},
            {'y', "`/"}, {'Y', "`/"},
            {'z', "2"}, {'Z', "2"}
        };

        string result = "";
        foreach (char c in text)
        {
            if (leetDict.ContainsKey(c))
                result += leetDict[c];
            else
                result += c;
        }

        return result;
    }
}