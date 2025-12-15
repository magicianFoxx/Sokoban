using Microsoft.Xna.Framework;
using System;

namespace Sokoban
{
    public class EditorCursor
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public void Move(int dx, int dy, Level level)
        {
            int nx = X + dx;
            int ny = Y + dy;

            if (nx < 0 || ny < 0 || nx >= level.Width || ny >= level.Height)
                return;

            X = nx;
            Y = ny;
        }
    }
}
