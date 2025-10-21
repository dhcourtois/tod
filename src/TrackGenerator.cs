using System;

namespace TOD
{
    // T008: TrackGenerator with deterministic seeded Random
    class TrackGenerator
    {
        private readonly Random random;
        private readonly int width;
        private int currentOffset;
        private int roadWidth;
        
        public TrackGenerator(Random random, int width)
        {
            this.random = random;
            this.width = width;
            this.roadWidth = Math.Max(8, width / 3); // Adaptive road width (1/3 of screen)
            this.currentOffset = (width - roadWidth) / 2; // Start centered
        }
        
        public string GenerateRow(int trackLevel)
        {
            // T014: Curvature step and clamping
            var config = Constants.TrackLevelConfigs[trackLevel];
            
            // Determine curvature delta
            int delta;
            if (trackLevel == 4 && random.NextDouble() < config.BiasBurstChance)
            {
                // L4 bias bursts
                delta = random.Next(-config.MaxStep, config.MaxStep + 1);
            }
            else
            {
                delta = random.Next(-config.MaxStep, config.MaxStep + 1);
            }
            
            currentOffset += delta;
            
            // Clamp to valid range
            int minOffset = 2;
            int maxOffset = width - roadWidth - 2;
            currentOffset = Math.Clamp(currentOffset, minOffset, maxOffset);
            
            return null; // Don't need full string, just track position
        }
        
        public int GetRoadWidth() => roadWidth;
        public int GetCurrentOffset() => currentOffset;
        
        public void SetRoadWidth(int newWidth)
        {
            roadWidth = Math.Max(6, Math.Min(newWidth, width / 2));
        }
    }
}
