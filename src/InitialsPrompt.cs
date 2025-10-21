using System;
using System.Linq;
using System.Text;

namespace TOD
{
    // T032: InitialsPrompt - Sanitize and capture player initials
    class InitialsPrompt
    {
        public static string? CaptureInitials(int minTop = 0)
        {
            Console.CursorVisible = true;

            int width = Math.Clamp(Console.WindowWidth - 4, 40, 70);
            int height = 8;
            int startX = Math.Max(0, (Console.WindowWidth - width) / 2);
            int startY = Math.Max(0, (Console.WindowHeight - height) / 2);
            if (startY < minTop)
                startY = minTop;
            if (startY + height >= Console.WindowHeight)
                startY = Math.Max(0, Console.WindowHeight - height - 1);

            void WriteFramed(int offset, string content, ConsoleColor? color = null)
            {
                string trimmed = content.Length > width - 2 ? content[..(width - 2)] : content;
                Console.SetCursorPosition(startX, startY + offset);
                if (color.HasValue) Console.ForegroundColor = color.Value;
                Console.Write("║" + trimmed.PadRight(width - 2) + "║");
                if (color.HasValue) Console.ResetColor();
            }

            Console.SetCursorPosition(startX, startY);
            Console.Write("╔" + new string('═', width - 2) + "╗");
            WriteFramed(1, "¡Nuevo récord!", ConsoleColor.Yellow);
            Console.SetCursorPosition(startX, startY + 2);
            Console.Write("╠" + new string('═', width - 2) + "╣");
            WriteFramed(3, "Ingresa tus iniciales (3 caracteres)");
            WriteFramed(4, "Solo letras o números.");

            const string inputLabel = "   Iniciales: ";
            WriteFramed(5, inputLabel + "___");
            WriteFramed(6, "ENTER guarda   │   ESC cancela", ConsoleColor.DarkGray);
            Console.SetCursorPosition(startX, startY + 7);
            Console.Write("╚" + new string('═', width - 2) + "╝");

            int inputX = startX + 1 + inputLabel.Length;
            int inputY = startY + 5;
            var buffer = new StringBuilder();

            void RenderBuffer()
            {
                Console.SetCursorPosition(inputX, inputY);
                var slots = new char[] { '_', '_', '_' };
                for (int i = 0; i < buffer.Length && i < slots.Length; i++)
                {
                    slots[i] = buffer[i];
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write(new string(slots));
                Console.ResetColor();
                Console.SetCursorPosition(inputX + Math.Min(buffer.Length, slots.Length), inputY);
            }

            while (true)
            {
                RenderBuffer();
                var keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.Escape)
                {
                    Console.CursorVisible = false;
                    Console.SetCursorPosition(0, startY + height + 1);
                    return null;
                }

                if (keyInfo.Key == ConsoleKey.Enter)
                {
                    if (buffer.Length == 0)
                    {
                        Console.CursorVisible = false;
                        Console.SetCursorPosition(0, startY + height + 1);
                        return null;
                    }

                    var sanitized = Sanitize(buffer.ToString());
                    Console.CursorVisible = false;
                    Console.SetCursorPosition(0, startY + height + 1);
                    return sanitized;
                }

                if (keyInfo.Key == ConsoleKey.Backspace)
                {
                    if (buffer.Length > 0)
                        buffer.Length -= 1;
                    continue;
                }

                char ch = keyInfo.KeyChar;
                if (char.IsLetterOrDigit(ch) && buffer.Length < 3)
                {
                    buffer.Append(char.ToUpperInvariant(ch));
                }
            }
        }
        
        public static string? Sanitize(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;
            
            // Convert to uppercase
            input = input.ToUpperInvariant();
            
            // Filter to A-Z, 0-9 only
            var validChars = input.Where(c => (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')).ToArray();
            
            // Pad with '-' or truncate to exactly 3 chars
            if (validChars.Length == 0)
                return null;
            
            if (validChars.Length < 3)
            {
                var padded = new string(validChars) + new string('-', 3 - validChars.Length);
                return padded;
            }
            
            if (validChars.Length > 3)
                return new string(validChars, 0, 3);
            
            return new string(validChars);
        }
    }
}
