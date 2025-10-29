using System;

namespace XOGame.Contracts
{
    /// <summary>
    /// Contract for console input/output operations
    /// </summary>
    public interface IConsole
    {
        /// <summary>
        /// Writes text to console
        /// </summary>
        /// <param name="value">Text to write</param>
        void Write(string value);

        /// <summary>
        /// Writes text to console with newline
        /// </summary>
        /// <param name="value">Text to write</param>
        void WriteLine(string value);

        /// <summary>
        /// Writes newline to console
        /// </summary>
        void WriteLine();

        /// <summary>
        /// Reads a line from console
        /// </summary>
        /// <returns>Input string</returns>
        string? ReadLine();

        /// <summary>
        /// Reads a key from console
        /// </summary>
        /// <returns>Console key info</returns>
        ConsoleKeyInfo ReadKey();

        /// <summary>
        /// Clears the console
        /// </summary>
        void Clear();

        /// <summary>
        /// Sets the console title
        /// </summary>
        /// <param name="title">Title to set</param>
        void SetTitle(string title);

        /// <summary>
        /// Sets the console foreground color
        /// </summary>
        /// <param name="color">Color to set</param>
        void SetForegroundColor(ConsoleColor color);

        /// <summary>
        /// Resets the console color to default
        /// </summary>
        void ResetColor();
    }
}
