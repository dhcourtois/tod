using System;
using System.Collections.Generic;

namespace TOD
{
    // T009, T010, T012: Difficulty pacing, Track Level configs, Glyphs
    static class Constants
    {
        // T009: Difficulty pacing (milliseconds per frame)
        public static readonly Dictionary<Difficulty, int> DifficultyPacing = new()
        {
            { Difficulty.Facil, 130 },
            { Difficulty.Medio, 95 },
            { Difficulty.Dificil, 70 },
            { Difficulty.Pesadilla, 45 }
        };
        
        // T010: Track Level configurations
        public class TrackLevelConfig
        {
            public int MaxStep { get; set; }
            public double BiasBurstChance { get; set; }
        }
        
        public static readonly Dictionary<int, TrackLevelConfig> TrackLevelConfigs = new()
        {
            { 1, new TrackLevelConfig { MaxStep = 1, BiasBurstChance = 0.0 } },
            { 2, new TrackLevelConfig { MaxStep = 2, BiasBurstChance = 0.0 } },
            { 3, new TrackLevelConfig { MaxStep = 3, BiasBurstChance = 0.0 } },
            { 4, new TrackLevelConfig { MaxStep = 4, BiasBurstChance = 0.15 } }
        };
        
        // T012: Wall and car glyphs with ASCII_SAFE support
        private static readonly bool asciiSafe = 
            Environment.GetEnvironmentVariable("TOD_ASCII_SAFE") == "1";
        
        public static char GetWallGlyph()
        {
            return asciiSafe ? '#' : '█';
        }
        
        public static readonly char CarGlyph = '0';
    }
}
