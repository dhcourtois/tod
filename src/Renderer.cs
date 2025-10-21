using System;
using System.Text;

namespace TOD
{
    // T007: Renderer with HUD and efficient track rendering
    class Renderer
    {
        private readonly int width;
        private readonly int height;
        private readonly int hudHeight = 2;
        private int[] leftMargins; // Track left edge positions for scroll effect
        private int roadWidth;
    public int LastOverlayBottomY { get; private set; }
        
        public Renderer(int width, int height)
        {
            this.width = width;
            this.height = height;
            this.leftMargins = new int[height];
        }
        
        public void InitializeTrack(int initialOffset, int roadWidth)
        {
            this.roadWidth = roadWidth;
            // Initialize all rows with same offset
            int trackRows = height - hudHeight;
            this.leftMargins = new int[trackRows];
            for (int i = 0; i < leftMargins.Length; i++)
            {
                leftMargins[i] = initialOffset;
            }
        }
        
        public void DrawHUD(string title, Difficulty difficulty, int trackLevel, int score)
        {
            Console.SetCursorPosition(0, 0);
            var line = $"TOD | {difficulty} | L{trackLevel} | Score: {score}".PadRight(width);
            Console.Write(line);
            Console.SetCursorPosition(0, 1);
            Console.Write(new string('─', width));
        }
        
        public void ScrollTrack(int newLeftMargin)
        {
            // Scroll margins up (like the example)
            for (int i = 0; i < leftMargins.Length - 1; i++)
            {
                leftMargins[i] = leftMargins[i + 1];
            }
            leftMargins[leftMargins.Length - 1] = newLeftMargin;
        }
        
        public void DrawTrack()
        {
            char wall = Constants.GetWallGlyph();
            
            // Draw track
            for (int y = hudHeight; y < height; y++)
            {
                int trackY = y - hudHeight;
                if (trackY < 0 || trackY >= leftMargins.Length) continue;
                
                int left = leftMargins[trackY];
                int right = left + roadWidth;
                
                Console.SetCursorPosition(0, y);
                
                // Left padding (grass/ground)
                if (left > 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(new string('░', left));
                    Console.ResetColor();
                }
                
                // Wall | Road | Wall
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(wall);
                Console.ResetColor();
                
                // Road surface
                int inside = Math.Max(0, right - left - 1);
                Console.ForegroundColor = ConsoleColor.DarkGray;
                // Use consistent visible pattern (no spaces that could hide the car)
                Console.Write(new string('·', inside));
                Console.ResetColor();
                
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write(wall);
                Console.ResetColor();
                
                // Right padding (grass/ground)
                int remain = Math.Max(0, width - (right + 1));
                if (remain > 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGreen;
                    Console.Write(new string('░', remain));
                    Console.ResetColor();
                }
            }
        }
        
        private void DrawHorizon()
        {
            // Sky
            Console.SetCursorPosition(0, hudHeight);
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write(new string(' ', width));
            Console.ResetColor();
            
            // Mountains - simple pattern
            Console.SetCursorPosition(0, hudHeight + 1);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            string mountains = GenerateMountains(width);
            Console.Write(mountains);
            Console.ResetColor();
            
            // Ground horizon line
            Console.SetCursorPosition(0, hudHeight + 2);
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.Write(new string('▓', width));
            Console.ResetColor();
        }
        
        private string GenerateMountains(int width)
        {
            char[] mountain = new char[width];
            int[] heights = { 0, 1, 2, 3, 3, 2, 1, 0 }; // Mountain pattern
            
            for (int i = 0; i < width; i++)
            {
                int patternIndex = (i * heights.Length / width) % heights.Length;
                int h = heights[patternIndex];
                
                mountain[i] = h switch
                {
                    3 => '▲',
                    2 => '▴',
                    1 => '.',
                    _ => ' '
                };
            }
            
            return new string(mountain);
        }
        
        public void DrawCar(int carX, int carY, string[] carSprite, ConsoleColor carColor)
        {
            int carHalf = carSprite[0].Length / 2;

            Console.ForegroundColor = carColor;
            Console.BackgroundColor = ConsoleColor.Black;

            for (int i = 0; i < carSprite.Length; i++)
            {
                int screenY = hudHeight + carY + i;
                if (screenY < hudHeight || screenY >= height) continue;

                string row = carSprite[i];
                for (int dx = 0; dx < row.Length; dx++)
                {
                    char pixel = row[dx];
                    if (pixel == ' ') continue;

                    int screenX = carX - carHalf + dx;
                    if (screenX < 0 || screenX >= width) continue;

                    Console.SetCursorPosition(screenX, screenY);
                    Console.Write(pixel);
                }
            }
            
            Console.ResetColor();
        }
        
        public bool CheckCarCollision(int carX, int carY, string[] carSprite)
        {
            int carHalf = carSprite[0].Length / 2;
            
            for (int i = 0; i < carSprite.Length; i++)
            {
                int trackY = carY + i;
                if (trackY < 0 || trackY >= leftMargins.Length) continue;
                
                int left = leftMargins[trackY];
                int right = left + roadWidth;
                
                string row = carSprite[i];
                for (int dx = 0; dx < row.Length; dx++)
                {
                    char c = row[dx];
                    if (c == ' ' || c == '\t') continue; // Skip transparent pixels
                    
                    int x = carX - carHalf + dx;
                    
                    // Check if car pixel hits wall
                    if (x <= left || x >= right)
                        return true;
                }
            }
            
            return false;
        }
        
        public void DrawGameOver(int finalScore)
        {
            int width = 60;
            int startX = Math.Max(0, (this.width - width) / 2);
            int centerY = height / 2 - 4;
            
            Console.SetCursorPosition(startX, centerY);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╔" + new string('═', width - 2) + "╗");
            
            Console.SetCursorPosition(startX, centerY + 1);
            Console.WriteLine("║" + new string(' ', width - 2) + "║");
            
            Console.SetCursorPosition(startX, centerY + 2);
            string title = "💥  G A M E   O V E R  💥";
            Console.WriteLine("║" + title.PadLeft((width - 2 + title.Length) / 2).PadRight(width - 2) + "║");
            
            Console.SetCursorPosition(startX, centerY + 3);
            Console.WriteLine("║" + new string(' ', width - 2) + "║");
            
            Console.SetCursorPosition(startX, centerY + 4);
            Console.WriteLine("╠" + new string('═', width - 2) + "╣");
            
            Console.SetCursorPosition(startX, centerY + 5);
            Console.ForegroundColor = ConsoleColor.Yellow;
            string scoreText = $"Score Final: {finalScore}";
            Console.WriteLine("║" + scoreText.PadLeft((width - 2 + scoreText.Length) / 2).PadRight(width - 2) + "║");
            Console.ResetColor();
            
            Console.SetCursorPosition(startX, centerY + 6);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("╚" + new string('═', width - 2) + "╝");
            Console.ResetColor();

            LastOverlayBottomY = centerY + 6;
        }
        
        public void Clear()
        {
            Console.Clear();
        }
        
        private string CenterText(string text)
        {
            int padding = Math.Max(0, (width - text.Length) / 2);
            return new string(' ', padding) + text;
        }
        
        public int GetPlayableHeight()
        {
            return height - hudHeight;
        }
        
        public (int min, int max) GetCarXBounds(int carY)
        {
            if (carY < 0 || carY >= leftMargins.Length)
                return (1, width - 2);
            
            int left = leftMargins[carY];
            return (left + 2, left + roadWidth - 2);
        }
    }
}
