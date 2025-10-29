using System;
using System.IO;
using XOGame.Contracts;

namespace XOGame.Tests.Helpers
{
    /// <summary>
    /// Mock console for testing display service
    /// </summary>
    public class MockConsole : IConsole
    {
        private readonly StringWriter _output;

        public MockConsole()
        {
            _output = new StringWriter();
        }

        public void Write(string value)
        {
            _output.Write(value);
        }

        public void WriteLine(string value)
        {
            _output.WriteLine(value);
        }

        public void WriteLine()
        {
            _output.WriteLine();
        }

        public string? ReadLine()
        {
            return "test input";
        }

        public ConsoleKeyInfo ReadKey()
        {
            return new ConsoleKeyInfo(' ', ConsoleKey.Spacebar, false, false, false);
        }

        public void Clear()
        {
            _output.GetStringBuilder().Clear();
        }

        public void SetTitle(string title)
        {
            // Mock implementation
        }

        public void SetForegroundColor(ConsoleColor color)
        {
            // Mock implementation
        }

        public void ResetColor()
        {
            // Mock implementation
        }

        public string GetOutput()
        {
            return _output.ToString();
        }
    }
}
