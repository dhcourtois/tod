using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Diagnostics;

namespace TOD
{
    class Program
    {
        static void Main(string[] args)
        {
            // T003: CLI argument parsing
            var config = ParseArgs(args);
            
            // T005: Console sizing and guard
            if (Console.WindowWidth < 40 || Console.WindowHeight < 20)
            {
                Console.WriteLine("TOD requires at least 40x20 terminal. Current: {0}x{1}", 
                    Console.WindowWidth, Console.WindowHeight);
                Environment.Exit(1);
            }
            
            // T043: Dynamic roadWidth scaling for small consoles
            if (Console.WindowWidth < 80 || Console.WindowHeight < 30)
            {
                config.Width = Math.Max(60, Console.WindowWidth);
                config.Height = Math.Max(24, Console.WindowHeight);
            }
            
            // T004: RNG seeding
            var random = new Random(config.Seed);
            
            // Initialize components
            var renderer = new Renderer(config.Width, config.Height);
            var input = new Input();
            var trackGen = new TrackGenerator(random, config.Width);
            var carRepo = new CarRepository(config.CarsPath);
            
            // Main menu loop
            ShowMainMenu(config, renderer, input, random, carRepo);
        }
        
        static RunConfig ParseArgs(string[] args)
        {
            var config = new RunConfig
            {
                Seed = Environment.TickCount,
                Width = 80,
                Height = 30,
                CarsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cars"),
                ScoresPath = Environment.GetEnvironmentVariable("TOD_SCORES_PATH") 
                    ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TOD")
            };
            
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--seed" when i + 1 < args.Length:
                        config.Seed = int.Parse(args[++i]);
                        break;
                    case "--cars" when i + 1 < args.Length:
                        config.CarsPath = args[++i];
                        break;
                    case "--width" when i + 1 < args.Length:
                        config.Width = int.Parse(args[++i]);
                        break;
                    case "--height" when i + 1 < args.Length:
                        config.Height = int.Parse(args[++i]);
                        break;
                    case "--scores" when i + 1 < args.Length:
                        config.ScoresPath = args[++i];
                        break;
                }
            }
            
            return config;
        }
        
        static void ShowMainMenu(RunConfig config, Renderer renderer, Input input, Random random, CarRepository carRepo)
        {
            int selected = 0;
            string[] options = { "Jugar", "Ver Scoreboard", "Acerca de", "Salir" };
            
            while (true)
            {
                Console.Clear();
                DrawMainMenuBox(options, selected);
                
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
                        switch (selected)
                        {
                            case 0: // Jugar
                                config.Difficulty = Menu.SelectDifficulty();
                                config.TrackLevel = Menu.SelectTrackLevel();
                                config.CarName = Menu.SelectCar(carRepo.ListCarNames());
                                StartGame(config, renderer, input, random, carRepo);
                                break;
                            case 1: // Scoreboard
                                ShowScoreboard(config);
                                break;
                            case 2: // Acerca de
                                ShowAbout();
                                break;
                            case 3: // Salir
                                return;
                        }
                        break;
                }
            }
        }
        
        static void DrawMainMenuBox(string[] options, int selected)
        {
            int width = 60;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = (Console.WindowHeight - 16) / 2;
            
            // ASCII Art Title
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(startX, startY);
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            Console.SetCursorPosition(startX, startY + 1);
            Console.WriteLine("║" + "████████╗ ██████╗ ██████╗".PadLeft((width - 2 + 27) / 2).PadRight(width - 2) + "║");
            Console.SetCursorPosition(startX, startY + 2);
            Console.WriteLine("║" + "╚══██╔══╝██╔═══██╗██╔══██╗".PadLeft((width - 2 + 28) / 2).PadRight(width - 2) + "║");
            Console.SetCursorPosition(startX, startY + 3);
            Console.WriteLine("║" + "   ██║   ██║   ██║██║  ██║".PadLeft((width - 2 + 28) / 2).PadRight(width - 2) + "║");
            Console.SetCursorPosition(startX, startY + 4);
            Console.WriteLine("║" + "   ██║   ██║   ██║██║  ██║".PadLeft((width - 2 + 28) / 2).PadRight(width - 2) + "║");
            Console.SetCursorPosition(startX, startY + 5);
            Console.WriteLine("║" + "   ██║   ╚██████╔╝██████╔╝".PadLeft((width - 2 + 28) / 2).PadRight(width - 2) + "║");
            Console.SetCursorPosition(startX, startY + 6);
            Console.WriteLine("║" + "   ╚═╝    ╚═════╝ ╚═════╝".PadLeft((width - 2 + 27) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 7);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("║" + "Text-Only Driver".PadLeft((width - 2 + 16) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 8);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("║" + "Reloaded".PadLeft((width - 2 + 8) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();

            Console.SetCursorPosition(startX, startY + 9);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            // Menu options
            for (int i = 0; i < options.Length; i++)
            {
                Console.SetCursorPosition(startX, startY + 10 + i);
                if (i == selected)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.White;
                    Console.Write("║  ► " + options[i].PadRight(width - 7) + " ║");
                    Console.ResetColor();
                }
                else
                {
                    Console.Write("║    " + options[i].PadRight(width - 7) + " ║");
                }
            }
            
            Console.SetCursorPosition(startX, startY + 10 + options.Length);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            Console.SetCursorPosition(startX, startY + 11 + options.Length);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("║" + "↑↓ Navegar  │  ENTER Seleccionar".PadLeft((width - 2 + 33) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 12 + options.Length);
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
        }
        
        static void StartGame(RunConfig config, Renderer renderer, Input input, Random random, CarRepository carRepo)
        {
            // Get selected car sprite
            var car = carRepo.GetCar(config.CarName) ?? carRepo.GetDefaultCar();
            var carSprite = car.GetSprite();
            var carColor = car.GetColor();
            
            var trackGen = new TrackGenerator(random, config.Width);
            
            // Initialize track buffer with current offset
            renderer.InitializeTrack(trackGen.GetCurrentOffset(), trackGen.GetRoadWidth());
            
            int score = 0;
            int playableHeight = renderer.GetPlayableHeight();
            int carY = playableHeight - carSprite.Length - 2; // Car Y in track space
            int carX = config.Width / 2; // Center horizontally
            
            var difficulty = config.Difficulty;
            var trackLevel = config.TrackLevel == 0 ? 1 : config.TrackLevel;
            
            int frameTime = Constants.DifficultyPacing[difficulty];
            var stopwatch = Stopwatch.StartNew();
            long lastFrame = 0;
            
            renderer.Clear();
            Console.CursorVisible = false;
            
            while (true)
            {
                long now = stopwatch.ElapsedMilliseconds;
                
                // SIEMPRE procesar input rápidamente (sin esperar al frame)
                if (HandleInput(input, ref carX, carY, renderer))
                {
                    Console.CursorVisible = true;
                    return; // ESC pressed
                }
                
                // Frame pacing para scroll de pista (NO para input)
                if (now - lastFrame < frameTime)
                {
                    Thread.Sleep(1);
                    continue;
                }
                lastFrame = now;
                
                // Generate new track position and scroll
                trackGen.GenerateRow(trackLevel);
                renderer.ScrollTrack(trackGen.GetCurrentOffset());
                
                // Render track
                renderer.DrawTrack();
                
                // Draw car on top
                renderer.DrawCar(carX, carY, carSprite, carColor);
                
                // Update HUD
                renderer.DrawHUD("TOD", difficulty, trackLevel, score);
                
                // Check collision
                if (renderer.CheckCarCollision(carX, carY, carSprite))
                {
                    renderer.DrawGameOver(score);
                    
                    // Capture initials
                    var initials = InitialsPrompt.CaptureInitials(renderer.LastOverlayBottomY + 2);
                    
                    if (!string.IsNullOrEmpty(initials))
                    {
                        var scoresRepo = new ScoresRepo(config.ScoresPath);
                        var entry = new ScoreEntry
                        {
                            Timestamp = DateTime.UtcNow.ToString("o"),
                            Initials = initials,
                            Score = score,
                            Difficulty = difficulty.ToString(),
                            TrackLevel = trackLevel,
                            Car = car.Name
                        };
                        scoresRepo.AppendScore(entry);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nRécord guardado.");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.WriteLine("\nRécord omitido.");
                        Console.ResetColor();
                    }
                    
                    Console.WriteLine("\nPresiona ESC para continuar...");
                    Console.CursorVisible = true;
                    while (!input.CheckEscape())
                    {
                        Thread.Sleep(10);
                    }
                    return;
                }
                
                score++;
            }
        }
        
        static bool HandleInput(Input input, ref int carX, int carY, Renderer renderer)
        {
            // Check ESC first
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                
                if (key == ConsoleKey.Escape)
                    return true;
                
                // Process movement
                var (minX, maxX) = renderer.GetCarXBounds(carY);
                
                if (key == ConsoleKey.LeftArrow)
                    carX = Math.Max(minX, carX - 1);
                else if (key == ConsoleKey.RightArrow)
                    carX = Math.Min(maxX, carX + 1);
            }
            
            return false;
        }
        
        static void ShowAbout()
        {
            Console.Clear();
            int width = 74;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = (Console.WindowHeight - 10) / 2;

            void WriteLineCentered(int offset, string content, ConsoleColor? color = null)
            {
                if (color.HasValue) Console.ForegroundColor = color.Value;
                Console.SetCursorPosition(startX, startY + offset);
                Console.WriteLine(content);
                if (color.HasValue) Console.ResetColor();
            }

            WriteLineCentered(0, "╔" + new string('═', width - 2) + "╗");
            WriteLineCentered(1, "║" + "ACERCA DE TOD".PadLeft((width - 2 + 13) / 2).PadRight(width - 2) + "║", ConsoleColor.Yellow);
            WriteLineCentered(2, "╠" + new string('═', width - 2) + "╣");
            WriteLineCentered(3, "║" + "Text-Only Driver (TOD) es un homenaje a los arcades de manejo".PadRight(width - 2) + "║");
            WriteLineCentered(4, "║" + "Desarrollado completamente en consola, con pistas procedurales y".PadRight(width - 2) + "║");
            WriteLineCentered(5, "║" + "vehículos ASCII Texterizados y personalizables.".PadRight(width - 2) + "║");
            WriteLineCentered(6, "║" + "Equipa tu coche, mejora tu reflejos y domina la pista.".PadRight(width - 2) + "║");
            WriteLineCentered(7, "╠" + new string('═', width - 2) + "╣");
            WriteLineCentered(8, "║" + "Autoría: Bin3dfx - Ejemplo - Copilot - 2025".PadLeft((width - 2 + 30) / 2).PadRight(width - 2) + "║", ConsoleColor.Cyan);
            WriteLineCentered(9, "╠" + new string('═', width - 2) + "╣");
            WriteLineCentered(10, "║" + "Presiona ENTER para regresar".PadLeft((width - 2 + 28) / 2).PadRight(width - 2) + "║", ConsoleColor.DarkGray);
            WriteLineCentered(11, "╚" + new string('═', width - 2) + "╝");

            while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
        }

        static void ShowScoreboard(RunConfig config)
        {
            Console.Clear();
            
            var scoresRepo = new ScoresRepo(config.ScoresPath);
            var topScores = scoresRepo.GetTopScores(10);
            
            int width = 80;
            int startX = (Console.WindowWidth - width) / 2;
            int startY = 2;
            
            // Title
            Console.SetCursorPosition(startX, startY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            Console.SetCursorPosition(startX, startY + 1);
            string title = "🏆  TOP 10 SCORES  🏆";
            Console.WriteLine("║" + title.PadLeft((width - 2 + title.Length) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, startY + 2);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            if (topScores.Count == 0)
            {
                Console.SetCursorPosition(startX, startY + 3);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("║" + "No hay scores aún. ¡Sé el primero!".PadLeft((width - 2 + 34) / 2).PadRight(width - 2) + "║");
                Console.ResetColor();
                Console.SetCursorPosition(startX, startY + 4);
                Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            }
            else
            {
                // Header
                Console.SetCursorPosition(startX, startY + 3);
                Console.ForegroundColor = ConsoleColor.Cyan;
                string header = "│ # │  INIT │  SCORE  │  DIFICULTAD │ LVL │      COCHE      │";
                Console.WriteLine("║" + header.PadRight(width - 2) + "║");
                Console.ResetColor();
                
                Console.SetCursorPosition(startX, startY + 4);
                Console.WriteLine("╠" + new string('═', width - 2) + "╣");
                
                // Scores
                for (int i = 0; i < topScores.Count; i++)
                {
                    var s = topScores[i];
                    Console.SetCursorPosition(startX, startY + 5 + i);
                    
                    // Color for top 3
                    if (i == 0) Console.ForegroundColor = ConsoleColor.Yellow;
                    else if (i == 1) Console.ForegroundColor = ConsoleColor.White;
                    else if (i == 2) Console.ForegroundColor = ConsoleColor.DarkYellow;
                    else Console.ForegroundColor = ConsoleColor.Gray;
                    
                    string rank = (i + 1).ToString().PadLeft(2);
                    string initials = s.Initials.PadRight(5);
                    string score = s.Score.ToString().PadLeft(7);
                    string diff = s.Difficulty.PadRight(11);
                    string lvl = $"L{s.TrackLevel}".PadRight(3);
                    string car = s.Car.PadRight(15);
                    
                    string line = $"│{rank} │ {initials} │{score} │ {diff} │ {lvl} │ {car} │";
                    Console.WriteLine("║" + line.PadRight(width - 2) + "║");
                    Console.ResetColor();
                }
                
                Console.SetCursorPosition(startX, startY + 5 + topScores.Count);
                Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            }
            
            // Footer
            int footerY = topScores.Count == 0 ? startY + 5 : startY + 6 + topScores.Count;
            Console.SetCursorPosition(startX, footerY);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("║" + "Presiona ESC para volver al menú".PadLeft((width - 2 + 33) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, footerY + 1);
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
            
            // Wait for ESC
            while (true)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.Escape)
                    break;
            }
        }
    }
    
    // T002: Core data structures
    class RunConfig
    {
        public int Seed { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string CarsPath { get; set; }
        public string ScoresPath { get; set; }
        public Difficulty Difficulty { get; set; }
        public int TrackLevel { get; set; }
        public string CarName { get; set; }
    }
    
    enum Difficulty
    {
        Facil,    // ~130ms
        Medio,    // ~95ms
        Dificil,  // ~70ms
        Pesadilla // ~45ms
    }
}
