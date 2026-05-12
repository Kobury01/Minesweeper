using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minesweeper.Logic.Fields
{
    public class SafeField : Field
    {
        public override bool IsMine => false;
        public int AdjacentMines { get; set; }
    }
}
