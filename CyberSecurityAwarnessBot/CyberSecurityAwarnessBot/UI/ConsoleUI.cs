using System;
using System.Threading;

namespace CyberSecurityAwarnessBot.UI
{
    public static class ConsoleUI
    {
        public static void DisplayHeader()
        {
            Console.Clear();

            DrawLine(ConsoleColor.DarkCyan);
            CenterText("CYBERSECURITY AWARENESS BOT", ConsoleColor.Cyan);
            DrawLine(ConsoleColor.DarkCyan);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(@"
      ██████╗██╗   ██╗██████╗ ███████╗██████╗ 
     ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗
     ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝
     ██║       ╚██╔╝  ██╔══██╗██╔══╝  ██╔══██╗
     ╚██████╗   ██║   ██████╔╝███████╗██║  ██║
      ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝
");

            Console.ResetColor();

            CenterText("Stay Alert | Stay Secure | Stay Informed", ConsoleColor.Yellow);
            Console.WriteLine();
        }

        public static void WriteBotMessage(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("BOT");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("] ➜ ");
            Console.ResetColor();

            TypeText(message, 15);
            Console.WriteLine();
        }

        public static void WriteUserPrompt(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("YOU");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("] ➜ ");
            Console.ResetColor();

            Console.Write(message);
        }

        public static void WriteError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("✖ ERROR: " + message);
            Console.ResetColor();
        }

        public static void WriteSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✔ SUCCESS: " + message);
            Console.ResetColor();
        }

        // ------------------------
        // Helpers
        // ------------------------

        private static void DrawLine(ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(new string('═', Console.WindowWidth - 1));
            Console.ResetColor();
        }

        private static void CenterText(string text, ConsoleColor color)
        {
            int leftPadding = (Console.WindowWidth - text.Length) / 2;
            Console.ForegroundColor = color;
            Console.WriteLine(new string(' ', Math.Max(0, leftPadding)) + text);
            Console.ResetColor();
        }

        private static void TypeText(string text, int delay = 20)
        {
            foreach (char c in text)
            {
                Console.Write(c);

                // Slight randomness for more "natural typing"
                Thread.Sleep(delay + new Random().Next(0, 10));
            }
        }
    }
}