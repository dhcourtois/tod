using System;

namespace TOD
{
    // T006: Non-blocking input loop
    class Input
    {
        public enum Direction
        {
            None,
            Left,
            Right
        }
        
        public Direction GetDirection()
        {
            if (!Console.KeyAvailable)
                return Direction.None;
            
            var key = Console.ReadKey(intercept: true);
            
            return key.Key switch
            {
                ConsoleKey.LeftArrow => Direction.Left,
                ConsoleKey.RightArrow => Direction.Right,
                _ => Direction.None
            };
        }
        
        public bool CheckEscape()
        {
            if (!Console.KeyAvailable)
                return false;
            
            var key = Console.ReadKey(intercept: true);
            return key.Key == ConsoleKey.Escape;
        }
    }
}
