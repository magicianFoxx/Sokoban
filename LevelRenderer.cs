using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Sokoban
{
    public class LevelRenderer
    {
        Level level;
        EditorCursor cursor;

        SpriteBatch spriteBatch;
        Texture2D wall, floor, box, goal, player;

        int tileSize = 64;

        public LevelRenderer(Level level, SpriteBatch sb, ContentManager content)
        {
            this.level = level;
            spriteBatch = sb;

            wall = content.Load<Texture2D>("wall");
            floor = content.Load<Texture2D>("floor");
            box = content.Load<Texture2D>("box");
            goal = content.Load<Texture2D>("goal");
            player = content.Load<Texture2D>("player");
        }

        public void SetCursor(EditorCursor cursor)
        {
            this.cursor = cursor;
        }

        public void Draw()
        {
            for (int y = 0; y < level.Height; y++)
            {
                for (int x = 0; x < level.Width; x++)
                {
                    Rectangle r = new Rectangle(x * tileSize, y * tileSize, tileSize, tileSize);

                    spriteBatch.Draw(floor, r, Color.White);

                    if (level.GetGround(x, y) == '#')
                        spriteBatch.Draw(wall, r, Color.White);

                    if (level.GetGround(x, y) == 'G')
                        spriteBatch.Draw(goal, r, Color.White);

                    if (level.GetEntity(x, y) == 'B')
                        spriteBatch.Draw(box, r, Color.White);

                    if (level.GetEntity(x, y) == 'P')
                        spriteBatch.Draw(player, r, Color.White);
                }
            }

            if (cursor != null)
            {
                Rectangle cr = new Rectangle(
                    cursor.X * tileSize,
                    cursor.Y * tileSize,
                    tileSize,
                    tileSize
                );

                spriteBatch.Draw(floor, cr, Color.Red * 0.4f);
            }
        }
    }
}
