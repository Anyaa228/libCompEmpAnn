using System;

namespace libCompEmpAnn;

public static class ConsoleInput
{
    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
            Console.WriteLine("Ошибка: введите число.");
        }
    }
}