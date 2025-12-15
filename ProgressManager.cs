using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Sokoban
{
    public static class ProgressManager
    {
        static string path =
            Path.Combine(AppContext.BaseDirectory, "progress.json");

        public static ProgressData Load()
        {
            if (!File.Exists(path))
                return new ProgressData();

            return JsonSerializer.Deserialize<ProgressData>(
                File.ReadAllText(path)
            );
        }

        public static void Save(ProgressData data)
        {
            File.WriteAllText(
                path,
                JsonSerializer.Serialize(data, new JsonSerializerOptions
                {
                    WriteIndented = true
                })
            );
        }
    }
}
