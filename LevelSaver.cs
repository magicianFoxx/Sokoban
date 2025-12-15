using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace Sokoban
{
    public static class LevelSaver
    {
        public static void Save(Level level, string path)
        {
            string[] map = new string[level.Height];

            for (int y = 0; y < level.Height; y++)
            {
                char[] row = new char[level.Width];
                for (int x = 0; x < level.Width; x++)
                    row[x] = level.GetEntity(x, y) != '.'
                        ? level.GetEntity(x, y)
                        : level.GetGround(x, y);

                map[y] = new string(row);
            }

            var data = new LevelData { map = map };
            File.WriteAllText(path, JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
        }
    }

}
