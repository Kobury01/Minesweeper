using System.Windows.Forms;

namespace Minesweeper.UI.Controls
{
    public class FieldButton : Button
    {
        public int Row { get; }
        public int Col { get; }

        public FieldButton(int row, int col)
        {
            Row = row;
            Col = col;

            Width = 30;
            Height = 30;
            Font = new System.Drawing.Font("Arial", 9, System.Drawing.FontStyle.Bold);
        }
    }
}
