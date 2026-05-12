using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minesweeper.Logic
{
    public delegate void GameWonHandler();
    public delegate void GameLostHandler();
    public delegate void FieldRevealedHandler(int row, int col);
}
