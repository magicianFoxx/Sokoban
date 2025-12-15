using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;

namespace Sokoban
{
    public static class LevelLoader
    {
        public static Level Load(string path)
        {
            var json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<LevelData>(json);
            return new Level(data.map);
        }
    }
}
