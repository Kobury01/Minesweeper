using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Minesweeper.Logic.Fields;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Minesweeper.Logic
{
    public class GameBoard
    {
        public int Rows { get; }
        public int Cols { get; }
        public int TotalMines { get; }

        private Field[,] fields;
        private bool gameOver;
        private bool gameWon;

        public event GameWonHandler OnGameWon;
        public event GameLostHandler OnGameLost;
        public event FieldRevealedHandler OnFieldRevealed;

        public GameBoard(int rows, int cols, int mines)
        {
            Rows = rows;
            Cols = cols;
            TotalMines = mines;
            Initialize();
        }

        public void Initialize()
        {
            gameOver = false;
            gameWon = false;
            fields = new Field[Rows, Cols];

            PlaceMines();
            PlaceSafeFields();
            CalculateAdjacentMines();
        }

        public Field GetField(int row, int col) => fields[row, col];
        public bool IsGameOver => gameOver;
        public bool IsGameWon => gameWon;


        public void RevealField(int row, int col)
        {
            if (gameOver) return;

            var field = fields[row, col];
            if (field.IsRevealed || field.IsFlagged) return;

            field.Reveal();
            OnFieldRevealed?.Invoke(row, col);

            if (field.IsMine)
            {
                gameOver = true;
                RevealAllMines();
                OnGameLost?.Invoke();
                return;
            }

            var safeField = (SafeField)field;
            if (safeField.AdjacentMines == 0)
                RevealNeighbors(row, col);

            CheckWinCondition();
        }
        public void ToggleFlag(int row, int col)
        {
            if (gameOver) return;

            var field = fields[row, col];
            if (!field.IsRevealed)
                field.IsFlagged = !field.IsFlagged;
        }
        public int FlagCount =>
            GetAllFields().Count(f => f.IsFlagged);
        public int RemainingMines => TotalMines - FlagCount;



        private void PlaceMines()
        {
            var random = new Random();
            var minePositions = new HashSet<(int, int)>();

            while (minePositions.Count < TotalMines)
            {
                int r = random.Next(Rows);
                int c = random.Next(Cols);
                minePositions.Add((r, c));
            }

            foreach (var (r, c) in minePositions)
                fields[r, c] = new MineField();
        }

        private void PlaceSafeFields()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    if (fields[r, c] == null)
                        fields[r, c] = new SafeField();
        }

        private void CalculateAdjacentMines()
        {
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (fields[r, c] is SafeField safeField)
                    {
                        safeField.AdjacentMines = GetNeighbors(r, c)
                            .Count(f => f.IsMine);
                    }
                }
            }
        }

        private void RevealNeighbors(int row, int col)
        {
            foreach (var (r, c) in GetNeighborCoords(row, col))
            {
                var neighbor = fields[r, c];
                if (!neighbor.IsRevealed && !neighbor.IsFlagged)
                    RevealField(r, c);
            }
        }

        private void RevealAllMines()
        {
            var mines = GetAllFieldsWithCoords()
                .Where(x => x.field.IsMine && !x.field.IsRevealed);

            foreach (var (r, c, field) in mines)
            {
                field.Reveal();
                OnFieldRevealed?.Invoke(r, c);
            }
        }

        private void CheckWinCondition()
        {
            bool allSafeRevealed = GetAllFields()
                .Where(f => !f.IsMine)
                .All(f => f.IsRevealed);

            if (allSafeRevealed)
            {
                gameOver = true;
                gameWon = true;
                OnGameWon?.Invoke();
            }
        }

        private IEnumerable<Field> GetNeighbors(int row, int col) =>
            GetNeighborCoords(row, col).Select(pos => fields[pos.r, pos.c]);

        private IEnumerable<(int r, int c)> GetNeighborCoords(int row, int col)
        {
            for (int dr = -1; dr <= 1; dr++)
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dr == 0 && dc == 0) continue;
                    int nr = row + dr, nc = col + dc;
                    if (nr >= 0 && nr < Rows && nc >= 0 && nc < Cols)
                        yield return (nr, nc);
                }
        }

        private IEnumerable<Field> GetAllFields()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    yield return fields[r, c];
        }

        private IEnumerable<(int r, int c, Field field)> GetAllFieldsWithCoords()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Cols; c++)
                    yield return (r, c, fields[r, c]);
        }
    }
}