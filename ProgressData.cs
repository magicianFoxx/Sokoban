using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sokoban
{
    public class ProgressData
    {
        public HashSet<string> completedLevels { get; set; } = new();
    }
}
