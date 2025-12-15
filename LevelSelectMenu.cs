using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class LevelSelectMenu
    {
        public string[] LevelFiles { get; private set; }
        public int SelectedIndex { get; private set; }
        public int Columns = 4;

        private string folderPath;
        private ProgressData progress;

        public LevelSelectMenu(string folderPath, ProgressData progress)
        {
            this.progress = progress;

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            LevelFiles = Directory.GetFiles(folderPath, "*.json");
            SelectedIndex = 0;
        }

        public void Move(int dx, int dy)
        {
            if (LevelFiles.Length == 0)
                return;

            int x = SelectedIndex % Columns;
            int y = SelectedIndex / Columns;

            x += dx;
            y += dy;

            if (x < 0) x = Columns - 1;
            if (x >= Columns) x = 0;
            if (y < 0) y = 0;

            int idx = y * Columns + x;

            if (idx >= 0 && idx < LevelFiles.Length)
                SelectedIndex = idx;
        }

        public string GetSelectedLevel()
        {
            if (LevelFiles.Length == 0)
                return null;

            return LevelFiles[SelectedIndex];
        }
    }
}
