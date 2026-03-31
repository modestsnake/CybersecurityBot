# Cybersecurity Awareness Bot - Part 1

This is a .NET 10 console application developed for the PROG6221 POE Part 1.

## Features
- **Voice Greeting**: Plays a WAV audio greeting on startup (supported on Windows via `System.Media`).
- **ASCII Art Logo**: Displays a custom cybersecurity-themed ASCII art header.
- **Personalized Interaction**: Asks for the user's name and uses it throughout the conversation.
- **Basic Response System**: Responds to common questions about cybersecurity (passwords, phishing, safe browsing).
- **Input Validation**: Gracefully handles empty or unsupported inputs.
- **Enhanced UI**: Uses colored text, typing effects, and dividers for a better user experience.

## Project Structure
- `Program.cs`: Entry point of the application.
- `Chatbot.cs`: Contains the core logic for user interaction and responses.
- `UIHelper.cs`: Provides methods for console formatting and typing effects.
- `AudioPlayer.cs`: Handles the playback of the voice greeting.
- `ascii_art.txt`: Contains the ASCII art logo.
- `greeting.wav`: The voice greeting audio file.

## How to Run
1. Ensure you have the .NET 10 SDK installed.
2. Navigate to the project directory:
   ```bash
   cd CybersecurityBot
   ```
3. Build the project:
   ```bash
   dotnet build
   ```
4. Run the project:
   ```bash
   dotnet run
   ```

## Note on Audio Playback
The `System.Media.SoundPlayer` used in `AudioPlayer.cs` is a Windows-specific API. On non-Windows platforms, the application will display a text representation of the greeting instead of playing the audio to prevent crashes.
