using System;

namespace TOD
{
    // T016: Per-character collision detection
    class Collision
    {
        public bool CheckCollision(string trackRow, int carX, string carSprite)
        {
            // Check each character of the car sprite against the track
            for (int i = 0; i < carSprite.Length; i++)
            {
                int checkX = carX + i;
                
                // Bounds check
                if (checkX < 0 || checkX >= trackRow.Length)
                    return true;
                
                char carChar = carSprite[i];
                char trackChar = trackRow[checkX];
                
                // Collision if car glyph overlaps with wall
                if (carChar != ' ' && trackChar == Constants.GetWallGlyph())
                    return true;
            }
            
            return false;
        }
    }
}
