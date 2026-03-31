using System;
using System.Collections.Generic;

namespace CybersecurityBot
{
    public class Chatbot
    {
        private string _userName = "Guest";
        private readonly Dictionary<string, string> _responses;

        public Chatbot()
        {
            _responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "how are you?", "I'm doing great, thank you for asking! Ready to help you stay safe online." },
                { "what's your purpose?", "My purpose is to educate you on cybersecurity best practices and help you identify common online threats." },
                { "what can i ask you about?", "You can ask me about password safety, phishing, and safe browsing tips." },
                { "password safety", "Always use strong, unique passwords for each account. Consider using a password manager and enable Two-Factor Authentication (2FA) whenever possible." },
                { "phishing", "Phishing is a method where attackers send fraudulent messages to trick you into revealing sensitive information. Always check the sender's email address and avoid clicking suspicious links." },
                { "safe browsing", "Ensure you're visiting websites with HTTPS, avoid public Wi-Fi for sensitive transactions, and keep your browser and software up to date." }
            };
        }

        public void Start()
        {
            UIHelper.PrintHeader("CYBERSECURITY AWARENESS BOT");
            UIHelper.TypeText("Hello! I am your Cybersecurity Awareness Assistant.");
            UIHelper.TypeText("Before we begin, what is your name?");
            
            Console.Write("> ");
            _userName = Console.ReadLine() ?? "Guest";

            if (string.IsNullOrWhiteSpace(_userName))
            {
                _userName = "Guest";
            }

            UIHelper.TypeText($"Welcome, {_userName}! How can I assist you today?");
            UIHelper.PrintDivider();
            UIHelper.TypeText("Type 'exit' to end the conversation.");

            bool running = true;
            while (running)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{_userName}: ");
                Console.ResetColor();
                
                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrEmpty(input))
                {
                    UIHelper.TypeText("I didn't quite understand that. Could you rephrase?", 30, ConsoleColor.Yellow);
                    continue;
                }

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    running = false;
                    UIHelper.TypeText($"Goodbye, {_userName}! Stay safe online.", 30, ConsoleColor.Cyan);
                    continue;
                }

                string response = GetResponse(input);
                UIHelper.TypeText($"Bot: {response}", 30, ConsoleColor.Cyan);
                UIHelper.PrintDivider();
            }
        }

        private string GetResponse(string input)
        {
            foreach (var entry in _responses)
            {
                if (input.Contains(entry.Key, StringComparison.OrdinalIgnoreCase))
                {
                    return entry.Value;
                }
            }

            return "I'm sorry, I don't have information on that topic yet. Try asking about passwords, phishing, or safe browsing!";
        }
    }
}
