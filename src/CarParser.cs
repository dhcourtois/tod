using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TOD
{
    // T027: CarParser - Parse .car files with headers and sprite
    class CarParser
    {
        public static CarAsset Parse(string filePath)
        {
            if (!File.Exists(filePath))
                return null;
            
            try
            {
                var lines = File.ReadAllLines(filePath, Encoding.UTF8);
                var headers = new Dictionary<string, string>();
                var spriteLines = new List<string>();
                bool inSprite = false;
                
                foreach (var line in lines)
                {
                    if (!inSprite)
                    {
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            inSprite = true;
                            continue;
                        }
                        
                        if (line.StartsWith("#"))
                        {
                            var parts = line.Substring(1).Split(new[] { ':' }, 2);
                            if (parts.Length == 2)
                            {
                                headers[parts[0].Trim()] = parts[1].Trim();
                            }
                        }
                    }
                    else
                    {
                        // Sanitize sprite line - only allow █, 0, and spaces
                        var sanitized = SanitizeSpriteLine(line);
                        spriteLines.Add(sanitized);
                    }
                }
                
                if (spriteLines.Count == 0)
                    return null;
                
                var name = headers.ContainsKey("name") ? headers["name"] : Path.GetFileNameWithoutExtension(filePath);
                int width = spriteLines.Max(l => l.Length);
                int height = spriteLines.Count;
                
                return new CarAsset
                {
                    Name = name,
                    Width = width,
                    Height = height,
                    SpriteRows = spriteLines.ToArray(),
                    Meta = headers
                };
            }
            catch
            {
                return null;
            }
        }
        
        private static string SanitizeSpriteLine(string line)
        {
            // Preserve author-provided ASCII art; just normalize tabs to spaces
            return line.Replace('\t', ' ');
        }
    }
    
    class CarAsset
    {
        public string Name { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public string[] SpriteRows { get; set; }
        public Dictionary<string, string> Meta { get; set; }
        
        public string[] GetSprite()
        {
            // Return all rows for multi-line sprite
            return SpriteRows ?? new[] { "000" };
        }
        
        public int GetSpriteWidth()
        {
            return SpriteRows?.Length > 0 ? SpriteRows[0].Length : 3;
        }
        
        public ConsoleColor GetColor()
        {
            if (Meta != null && Meta.TryGetValue("color", out string colorName))
            {
                return colorName switch
                {
                    "Red" => ConsoleColor.Red,
                    "Yellow" => ConsoleColor.Yellow,
                    "Cyan" => ConsoleColor.Cyan,
                    "Green" => ConsoleColor.Green,
                    "Magenta" => ConsoleColor.Magenta,
                    "Blue" => ConsoleColor.Blue,
                    "White" => ConsoleColor.White,
                    _ => ConsoleColor.White
                };
            }
            return ConsoleColor.White;
        }
    }
}
