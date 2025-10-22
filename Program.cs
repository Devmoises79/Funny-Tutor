using System;
using System.Text.RegularExpressions; // Import to use Regex for input validation

public class FunnyCSharpTutor
{
    public static void Main()
    {
        var rand = new Random();

        // Array of programmer jokes
        string[] jokes = {
            "It works on my machine.",
            "I’m not lazy, I’m just in energy-saving mode.",
            "I would love to change the world, but they won’t give me the source code.",
            "My code doesn’t have bugs, it just develops random features.",
            "I’m not a great programmer; I’m just a good Googler.",
            "To err is human, to debug is divine.",
            "I don’t always test my code, but when I do, I do it in production.",
            "There’s no place like 127.0.0.1.",
            "Programmers don’t byte, they nibble a bit.",
            "Code never lies, comments sometimes do."
        };

        // Array of short lessons about C# commands
        string[] lessons = {
            "The 'if' statement — because sometimes life needs conditions.",
            "The 'for' loop — repeating mistakes efficiently since forever.",
            "The 'while' loop — because some bugs never end.",
            "The 'Random' class — for when you have no idea what you’re doing, but make it look intentional.",
            "The 'Console.WriteLine' — the programmer’s version of shouting into the void.",
            "The 'var' keyword — when you’re too lazy to write the full type name.",
            "The ternary operator '? :' — for when you want an 'if' statement in one line. Because time is money!"
        };

        bool continueRunning = true;

        Console.WriteLine("===== 🤓 Welcome to the Funny C# Tutor =====\n");

        while (continueRunning)
        {
            // Decide randomly whether to show a joke or a lesson
            int mode = rand.Next(2);

            // The ternary operator: quick 'if' for choosing what to show
            string output = (mode == 0)
                ? $"💡 Lesson: {lessons[rand.Next(lessons.Length)]}"
                : $"😂 Joke: {jokes[rand.Next(jokes.Length)]}";

            Console.WriteLine(output);

            Console.WriteLine("\nPress ENTER for another one, or type 'exit' to quit.");

            // Read user input
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";

            // Validate input: only empty (ENTER) or "exit" are allowed
            if (input == "exit")
            {
                continueRunning = false;
            }
            else if (input == "")
            {
                Console.Clear();
                Console.WriteLine("===== 🤓 Welcome to the Funny C# Tutor =====\n");
                continue;
            }
            else
            {
                // Check for invalid inputs (numbers, symbols, or random words)
                if (Regex.IsMatch(input, @"[^a-zA-Z\s]")) // detects numbers/symbols
                {
                    Console.WriteLine("\n⚠️  Invalid input: no numbers or symbols allowed!");
                }
                else
                {
                    Console.WriteLine("\n🤔 I didn’t understand that. Try pressing ENTER or typing 'exit'.");
                }

                Console.WriteLine("\nPress ENTER to continue...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("===== 🤓 Welcome to the Funny C# Tutor =====\n");
            }
        }

        Console.WriteLine("👋 Class dismissed! Remember: semicolons save lives.");
    }
}
