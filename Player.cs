using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class Player
    {
        Level level;

        public Player(Level level)
        {
            this.level = level;
        }

        public void Move(int dx, int dy)
        {
            level.TryMovePlayer(dx, dy);
        }
    }
}
