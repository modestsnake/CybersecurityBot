using System;
using System.Threading;

namespace CybersecurityBot
{
    public static class UIHelper
    {
        public static void PrintHeader(string text, ConsoleColor color = ConsoleColor.Cyan)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(new string('=', 60));
            Console.WriteLine(text.PadLeft((60 + text.Length) / 2).PadRight(60));
            Console.WriteLine(new string('=', 60));
            Console.ResetColor();
        }

        public static void TypeText(string text, int delay = 30, ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
            Console.ResetColor();
        }

        public static void PrintDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('-', 60));
            Console.ResetColor();
        }
    }
}
