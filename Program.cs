using System;
using System.IO;

namespace CybersecurityBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Play Voice Greeting
            AudioPlayer.PlayGreeting("greeting.wav");

            // 2. Display ASCII Art
            DisplayAsciiArt();

            // 3. Start Chatbot
            Chatbot bot = new Chatbot();
            bot.Start();
        }

        static void DisplayAsciiArt()
        {
            try
            {
                string asciiArt = File.ReadAllText("ascii_art.txt");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(asciiArt);
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Could not load ASCII art: {ex.Message}");
            }
        }
    }
}
