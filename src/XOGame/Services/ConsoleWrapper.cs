using System;
using XOGame.Contracts;

namespace XOGame.Services
{
    /// <summary>
    /// Console wrapper implementation for testability
    /// </summary>
    public class ConsoleWrapper : IConsole
    {
        public void Write(string value)
        {
            Console.Write(value);
        }

        public void WriteLine(string value)
        {
            Console.WriteLine(value);
        }

        public void WriteLine()
        {
            Console.WriteLine();
        }

        public string? ReadLine()
        {
            return Console.ReadLine();
        }

        public ConsoleKeyInfo ReadKey()
        {
            return Console.ReadKey();
        }

        public void Clear()
        {
            Console.Clear();
        }

        public void SetTitle(string title)
        {
            Console.Title = title;
        }

        public void SetForegroundColor(ConsoleColor color)
        {
            Console.ForegroundColor = color;
        }

        public void ResetColor()
        {
            Console.ResetColor();
        }
    }
}
