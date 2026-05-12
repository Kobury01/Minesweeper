using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Minesweeper.Logic.Fields
{
    public abstract class Field
    {
        public bool IsRevealed { get; protected set; }
        public bool IsFlagged { get; set; }

        public abstract bool IsMine { get; }

        public virtual void Reveal()
        {
            IsRevealed = true;
        }
    }
}