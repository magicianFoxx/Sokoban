using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class InputManager
    {
        KeyboardState current;
        KeyboardState previous;

        public void Update()
        {
            previous = current;
            current = Keyboard.GetState();
        }

        public bool IsPressed(Keys key)
        {
            return current.IsKeyDown(key) && !previous.IsKeyDown(key);
        }
    }
}
