using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class Level
    {
        char[][] ground;
        char[][] entities;

        public int PlayerX { get; private set; }
        public int PlayerY { get; private set; }

        public int Width => ground[0].Length;
        public int Height => ground.Length;

        public Level(string[] rows)
        {
            int h = rows.Length;
            int w = rows[0].Length;

            ground = new char[h][];
            entities = new char[h][];

            for (int y = 0; y < h; y++)
            {
                ground[y] = new char[w];
                entities[y] = new char[w];

                for (int x = 0; x < w; x++)
                {
                    char c = rows[y][x];
                    ground[y][x] = c == 'G' ? 'G' : '.';
                    entities[y][x] = '.';

                    if (c == '#')
                    {
                        ground[y][x] = '#';
                        entities[y][x] = '#';
                    }
                    else if (c == 'P')
                    {
                        entities[y][x] = 'P';
                        PlayerX = x;
                        PlayerY = y;
                    }
                    else if (c == 'B')
                    {
                        entities[y][x] = 'B';
                    }
                }
            }
        }

        public Level(int width, int height)
        {
            ground = new char[height][];
            entities = new char[height][];

            for (int y = 0; y < height; y++)
            {
                ground[y] = new char[width];
                entities[y] = new char[width];

                for (int x = 0; x < width; x++)
                {
                    ground[y][x] = '.';
                    entities[y][x] = '.';
                }
            }

            PlayerX = 0;
            PlayerY = 0;
        }

        public char GetGround(int x, int y) => ground[y][x];
        public char GetEntity(int x, int y) => entities[y][x];

        public bool TryMovePlayer(int dx, int dy)
        {
            int nx = PlayerX + dx;
            int ny = PlayerY + dy;

            if (entities[ny][nx] == '#')
                return false;

            if (entities[ny][nx] == 'B')
            {
                int bx = nx + dx;
                int by = ny + dy;

                if (entities[by][bx] != '.')
                    return false;

                entities[by][bx] = 'B';
                entities[ny][nx] = '.';
            }

            entities[PlayerY][PlayerX] = '.';
            entities[ny][nx] = 'P';

            PlayerX = nx;
            PlayerY = ny;
            return true;
        }

        public void SetWall(int x, int y)
        {
            ground[y][x] = '#';
            entities[y][x] = '.';
        }

        public void SetGoal(int x, int y)
        {
            ground[y][x] = 'G';
        }

        public void ClearCell(int x, int y)
        {
            ground[y][x] = '.';
            entities[y][x] = '.';
        }

        public void SetBox(int x, int y)
        {
            if (ground[y][x] != '#')
                entities[y][x] = 'B';
        }

        public void SetPlayer(int x, int y)
        {
            for (int yy = 0; yy < Height; yy++)
                for (int xx = 0; xx < Width; xx++)
                    if (entities[yy][xx] == 'P')
                        entities[yy][xx] = '.';

            entities[y][x] = 'P';
            PlayerX = x;
            PlayerY = y;
        }

        public bool IsCompleted()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (ground[y][x] == 'G' && entities[y][x] != 'B')
                        return false;
                }
            }
            return true;
        }
    }
}
