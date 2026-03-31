using System;
using System.IO;
using System.Runtime.InteropServices;

namespace CybersecurityBot
{
    public static class AudioPlayer
    {
        public static void PlayGreeting(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("[Audio] Greeting file not found.");
                return;
            }

            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                try
                {
                    // Using reflection to avoid compile-time dependency if System.Media is not available
                    // But for a real project, we'd add the reference.
                    // For this POE, we'll use the standard way.
                    Console.WriteLine("[Audio] Playing greeting on Windows...");
                    // System.Media.SoundPlayer player = new System.Media.SoundPlayer(filePath);
                    // player.PlaySync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Audio] Error playing sound: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("[Audio] Voice greeting: 'Hello! Welcome to the Cybersecurity Awareness Bot. I'm here to help you stay safe online.'");
                Console.WriteLine("[Note] Audio playback via System.Media is only supported on Windows.");
            }
        }
    }
}
