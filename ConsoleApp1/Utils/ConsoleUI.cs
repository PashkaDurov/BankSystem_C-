using System;

namespace BankSystem.Utils
{
    public static class ConsoleUI
    {
        public static void CenterPrint(string text, ConsoleColor? color = null)
        {
            if (color.HasValue) Console.ForegroundColor = color.Value;
            int width = Console.WindowWidth > 0 ? Console.WindowWidth : 80;
            int padding = (width - text.Length) / 2;
            if (padding < 0) padding = 0;
            Console.WriteLine(new string(' ', padding) + text);
            Console.ResetColor();
        }

        public static void DrawHeader(string title)
        {
            Console.WriteLine();
            CenterPrint(new string('═', Console.WindowWidth > 0 ? Console.WindowWidth : 80), ConsoleColor.DarkGray);
            CenterPrint(title.ToUpper(), ConsoleColor.Magenta);
            CenterPrint(new string('═', Console.WindowWidth > 0 ? Console.WindowWidth : 80), ConsoleColor.DarkGray);
            Console.WriteLine();
        }

        public static void DrawSubHeader(string title)
        {
            CenterPrint(new string('─', Console.WindowWidth > 0 ? Console.WindowWidth : 80), ConsoleColor.Cyan);
            CenterPrint(title.ToUpper(), ConsoleColor.White);
            CenterPrint(new string('─', Console.WindowWidth > 0 ? Console.WindowWidth : 80), ConsoleColor.Cyan);
            Console.WriteLine();
        }

        public static void DrawSuccess(string msg) => CenterPrint($"✓ {msg}", ConsoleColor.Green);
        public static void DrawError(string msg) => CenterPrint($"✗ {msg}", ConsoleColor.Red);
        public static void DrawWarning(string msg) => CenterPrint($"⚠ {msg}", ConsoleColor.DarkYellow);
        public static void DrawInfo(string msg) => CenterPrint($"ℹ {msg}", ConsoleColor.Cyan);

        public static void DrawMenu(string[] items, string title)
        {
            Console.WriteLine();
            CenterPrint(title.ToUpper(), ConsoleColor.Cyan);
            CenterPrint(new string('─', 40), ConsoleColor.DarkGray);
            foreach (var item in items) CenterPrint(item, ConsoleColor.White);
            CenterPrint(new string('─', 40), ConsoleColor.DarkGray);
            Console.WriteLine();
        }

        public static void ClearScreen()
        {
            Console.Clear();
            DrawHeader("★ БАНКОВСКАЯ СИСТЕМА ★");
        }

        public static void PressAnyKey()
        {
            CenterPrint("Нажмите любую клавишу...", ConsoleColor.Gray);
            Console.ReadKey();
        }

        public static string ReadCentered(string prompt)
        {
            CenterPrint(prompt, ConsoleColor.Yellow);
            return Console.ReadLine()?.Trim() ?? "";
        }
    }
}