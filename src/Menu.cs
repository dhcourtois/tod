using System;

namespace TOD
{
    // Menu system with cursor navigation and visual design
    class Menu
    {
        public static Difficulty SelectDifficulty()
        {
            var options = new[] {
                ("Fácil", "130ms/frame - Perfecto para principiantes"),
                ("Medio", "95ms/frame - Velocidad balanceada"),
                ("Difícil", "70ms/frame - Reto considerable"),
                ("Pesadilla", "45ms/frame - Solo para expertos")
            };
            
            int selected = ShowMenuWithCursor("SELECCIONAR DIFICULTAD", options);
            return (Difficulty)selected;
        }
        
        public static int SelectTrackLevel()
        {
            var options = new[] {
                ("L1 - Curvas Suaves", "Cambios graduales, ideal para aprender"),
                ("L2 - Curvas Moderadas", "Más variación en el terreno"),
                ("L3 - Curvas Agresivas", "Requiere atención constante"),
                ("L4 - Curvas Extremas", "Ráfagas impredecibles, máxima dificultad")
            };
            
            int selected = ShowMenuWithCursor("SELECCIONAR NIVEL DE PISTA", options);
            return selected + 1;
        }
        
        public static string SelectCar(string[] carNames)
        {
            if (carNames.Length == 0)
            {
                ShowMessage("No se encontraron coches disponibles", "Usando coche por defecto...");
                return "default";
            }
            
            var options = new (string, string)[carNames.Length];
            for (int i = 0; i < carNames.Length; i++)
            {
                options[i] = (carNames[i], $"Vehículo {i + 1}");
            }
            
            int selected = ShowMenuWithCursor("SELECCIONAR COCHE", options);
            return carNames[selected];
        }
        
        private static int ShowMenuWithCursor(string title, (string option, string desc)[] options)
        {
            int selected = 0;
            
            while (true)
            {
                Console.Clear();
                DrawBox(title, options, selected);
                
                var key = Console.ReadKey(true).Key;
                
                switch (key)
                {
                    case ConsoleKey.UpArrow:
                        selected = (selected - 1 + options.Length) % options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        selected = (selected + 1) % options.Length;
                        break;
                    case ConsoleKey.Enter:
                    case ConsoleKey.Spacebar:
                        return selected;
                }
            }
        }
        
        private static void DrawBox(string title, (string option, string desc)[] options, int selected)
        {
            int width = 70;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = (Console.WindowHeight - (options.Length + 8)) / 2;
            
            // Title
            Console.SetCursorPosition(startX, startY);
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            
            Console.SetCursorPosition(startX, startY + 1);
            string titlePadded = title.PadLeft((width - 2 + title.Length) / 2).PadRight(width - 2);
            Console.WriteLine("║" + titlePadded + "║");
            
            Console.SetCursorPosition(startX, startY + 2);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            // Options
            for (int i = 0; i < options.Length; i++)
            {
                Console.SetCursorPosition(startX, startY + 3 + i * 2);
                
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.Write("║ ► " + options[i].option.PadRight(width - 6) + " ║");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("║   " + options[i].option.PadRight(width - 6) + " ║");
                }
                
                // Description
                Console.SetCursorPosition(startX, startY + 4 + i * 2);
                string desc = "    " + options[i].desc;
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("║" + desc.PadRight(width - 2) + "║");
                Console.ResetColor();
            }
            
            // Bottom border
            Console.SetCursorPosition(startX, startY + 3 + options.Length * 2);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            // Instructions
            Console.SetCursorPosition(startX, startY + 4 + options.Length * 2);
            string instr = "↑↓ Navegar  │  ENTER Seleccionar";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("║" + instr.PadLeft((width - 2 + instr.Length) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 5 + options.Length * 2);
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
        }
        
        private static void ShowMessage(string title, string message)
        {
            Console.Clear();
            int width = 50;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = Console.WindowHeight / 2 - 3;
            
            Console.SetCursorPosition(startX, startY);
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            
            Console.SetCursorPosition(startX, startY + 1);
            Console.WriteLine("║" + title.PadLeft((width - 2 + title.Length) / 2).PadRight(width - 2) + "║");
            
            Console.SetCursorPosition(startX, startY + 2);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            Console.SetCursorPosition(startX, startY + 3);
            Console.WriteLine("║" + message.PadRight(width - 2) + "║");
            
            Console.SetCursorPosition(startX, startY + 4);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            Console.SetCursorPosition(startX, startY + 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("║" + "Presiona cualquier tecla...".PadLeft((width - 2 + 27) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 6);
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
            
            Console.ReadKey(true);
        }
    }
}
