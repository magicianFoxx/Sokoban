using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class ProgressData
    {
        public Dictionary<string, LevelStats> levels { get; set; } = new();
    }
}
